using Meziantou.Framework;
using Meziantou.Framework.Yaml.Nodes;
using static Meziantou.ProjectUpdater.Console.Internals.YamlParserUtilities;

namespace Meziantou.ProjectUpdater.Console.Updaters;

internal class AddPermissionToJiraWorkflow : IProjectUpdater
{
    public async ValueTask<ChangeDescription?> UpdateAsync(ProjectUpdaterContext context)
    {
        foreach (var file in context.LocalRepository.FindFile(".github/workflows/*.{yml,yaml}"))
        {
            await ProcessFile(context.LocalRepository, file);
        }

        return new ChangeDescription("Add `pull-requests: write` permissions to the jira job", description: "We prepare a change to the shared Jira pipeline. This will require write access to the pull request to edit its description.");
    }

    private static async Task ProcessFile(LocalRepository repository, FullPath path)
    {
        var yaml = LoadYamlDocument(File.ReadAllText(path));
        if (yaml is null)
            return;

        foreach (var document in yaml)
        {
            if (document.Contents is not YamlMapping rootNode)
                continue;

            var jobsNode = GetPropertyValue(rootNode, "jobs", StringComparison.OrdinalIgnoreCase);
            if (jobsNode is YamlMapping jobs)
            {
                foreach (var job in jobs)
                {
                    var uses = GetPropertyValue(job.Value, "uses", StringComparison.Ordinal);
                    var permissions = GetPropertyValue(job.Value, "permissions", StringComparison.Ordinal);
                    var with = GetProperty(job.Value, "with", StringComparison.Ordinal);
                    if (permissions is not null && GetScalarValue(uses)?.Contains("workleap/wl-reusable-workflows/.github/workflows/reusable-jira-workflow.yml", StringComparison.Ordinal) is true)
                    {
                        var contents = GetProperty(permissions, "contents", StringComparison.Ordinal);
                        var pullRequest = GetPropertyValue(permissions, "pull-requests", StringComparison.Ordinal);
                        if (pullRequest is null)
                        {
                            // Remove "with"
                            if (with is not null)
                            {
                                ((YamlMapping)job.Value!).Remove(with.Value.Key);
                            }

                            // Add pull-requests: write
                            if (contents is not null)
                            {
                                var permissionsMapping = (YamlMapping)permissions;
                                permissionsMapping.Insert(permissionsMapping.IndexOf(contents.Value) + 1, new(new YamlValue("pull-requests"), new YamlValue("write")));
                            }

                            await repository.UpdateFileAsync(path, (string _) => yaml.ToStringPreservingFormatting());

                            return;
                        }
                        else
                        {
                            throw new NotSupportedException($"Unexpected permissions for pull-requests: {GetScalarValue(pullRequest)}");
                        }
                    }
                }
            }
        }
    }
}
