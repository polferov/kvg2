using System.Diagnostics;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Backend;

partial class KvgClient(HttpClient client)
{
    [GeneratedRegex(
        """
        <li stop="(?<stop>\d+)">(?<name>[^\n]+)</li>
        """
    )]
    private partial Regex GetLookupRegex();

    public async Task<Stop[]> LookupStops(string query)
    {
        var url = $"https://kvg-internetservice-proxy.p.networkteam.com/internetservice/services/lookup/autocomplete?query={query}";
        var response = await client.GetStringAsync(url);
        var regex = GetLookupRegex();
        var matches = regex.Matches(response);
        return matches.Select(m => new Stop(m.Groups["stop"].Value, m.Groups["name"].Value)).ToArray();
    }

    public async Task<Info> GetInfo(string stop, string mode)
    {
        var url = $"https://kvg-internetservice-proxy.p.networkteam.com/internetservice/services/passageInfo/stopPassages/stop?mode={mode}&stop={stop}";
        var result = await client.GetFromJsonAsync<Info>(url)
            ?? throw new UnreachableException("Kvg API returned 'null'");
        return result;
    }
}
