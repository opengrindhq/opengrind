#include <algorithm>
#include <climits>
#include <set>
#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    long long minimumCost(string source, string target, vector<string>& original, vector<string>& changed, vector<int>& cost) {
        const long long INF = LLONG_MAX / 4;
        // Number every rule text.
        unordered_map<string, int> ids;
        for (const string& text : original) ids.emplace(text, (int)ids.size());
        for (const string& text : changed) ids.emplace(text, (int)ids.size());
        int m = (int)ids.size();

        // dist[a][b] is the cheapest chain of rules that turns text a into text b.
        vector<vector<long long>> dist(m, vector<long long>(m, INF));
        for (int a = 0; a < m; a++) dist[a][a] = 0;
        for (size_t r = 0; r < original.size(); r++) {
            int a = ids[original[r]], b = ids[changed[r]];
            dist[a][b] = min(dist[a][b], (long long)cost[r]);
        }
        for (int k = 0; k < m; k++)
            for (int i = 0; i < m; i++)
                if (dist[i][k] < INF)
                    for (int j = 0; j < m; j++)
                        dist[i][j] = min(dist[i][j], dist[i][k] + dist[k][j]);

        // best[p] is the least cost to put the first p letters right.
        int n = (int)source.size();
        set<int> lengths;
        for (const string& text : original) lengths.insert((int)text.size());
        vector<long long> best(n + 1, INF);
        best[0] = 0;
        for (int start = 0; start < n; start++) {
            if (best[start] >= INF) continue;
            if (source[start] == target[start]) best[start + 1] = min(best[start + 1], best[start]);
            for (int length : lengths) {
                int stop = start + length;
                if (stop > n) break;
                auto have = ids.find(source.substr(start, length)), want = ids.find(target.substr(start, length));
                if (have == ids.end() || want == ids.end()) continue;
                long long chain = dist[have->second][want->second];
                if (chain < INF) best[stop] = min(best[stop], best[start] + chain);
            }
        }
        return best[n] >= INF ? -1 : best[n];
    }
};
