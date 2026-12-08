#include <algorithm>
#include <array>
#include <climits>
#include <map>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    long long minimumCost(string source, string target, vector<string>& original, vector<string>& changed, vector<int>& cost) {
        const long long INF = LLONG_MAX / 4;
        // Number every distinct rule text.
        map<string, int> ids;
        auto addText = [&](const string& text) {
            if (!ids.count(text)) {
                int id = (int)ids.size();
                ids[text] = id;
            }
        };
        for (const string& text : original) addText(text);
        for (const string& text : changed) addText(text);
        int m = (int)ids.size();

        // Cheapest chain of rules between every pair of texts.
        vector<vector<long long>> dist(m, vector<long long>(m, INF));
        for (int i = 0; i < m; i++) dist[i][i] = 0;
        for (size_t r = 0; r < original.size(); r++) {
            int u = ids[original[r]], v = ids[changed[r]];
            dist[u][v] = min(dist[u][v], (long long)cost[r]);
        }
        for (int k = 0; k < m; k++)
            for (int i = 0; i < m; i++)
                for (int j = 0; j < m; j++)
                    if (dist[i][k] < INF && dist[k][j] < INF)
                        dist[i][j] = min(dist[i][j], dist[i][k] + dist[k][j]);

        // Prefix tree over the rule texts.
        vector<array<int, 26>> child(1);
        child[0].fill(-1);
        vector<int> finish(1, -1);
        for (const auto& entry : ids) {
            int node = 0;
            for (char ch : entry.first) {
                int c = ch - 'a';
                if (child[node][c] < 0) {
                    child[node][c] = (int)child.size();
                    array<int, 26> empty;
                    empty.fill(-1);
                    child.push_back(empty);
                    finish.push_back(-1);
                }
                node = child[node][c];
            }
            finish[node] = entry.second;
        }

        auto textsAt = [&](const string& s, int start) {
            vector<int> found(s.size() - start + 1, -1);
            int node = 0;
            for (int k = start; k < (int)s.size(); k++) {
                node = child[node][s[k] - 'a'];
                if (node < 0) break;
                if (finish[node] >= 0) found[k - start + 1] = finish[node];
            }
            return found;
        };

        int n = (int)source.size();
        vector<long long> best(n + 1, INF);
        best[0] = 0;
        for (int start = 0; start < n; start++) {
            if (best[start] >= INF) continue;
            if (source[start] == target[start]) best[start + 1] = min(best[start + 1], best[start]);
            vector<int> fromSource = textsAt(source, start);
            vector<int> fromTarget = textsAt(target, start);
            for (int length = 1; start + length <= n; length++) {
                int a = fromSource[length], b = fromTarget[length];
                if (a >= 0 && b >= 0 && dist[a][b] < INF)
                    best[start + length] = min(best[start + length], best[start] + dist[a][b]);
            }
        }
        return best[n] >= INF ? -1 : best[n];
    }
};
