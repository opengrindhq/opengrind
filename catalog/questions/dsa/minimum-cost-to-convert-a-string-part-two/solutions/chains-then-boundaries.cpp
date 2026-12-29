#include <algorithm>
#include <array>
#include <climits>
#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    long long minimumCost(string source, string target, vector<string>& original, vector<string>& changed, vector<int>& cost) {
        // Number every rule text, and find the cheapest chain of rules between each pair of texts.
        unordered_map<string, int> ids;
        for (const string& text : original) ids.emplace(text, (int)ids.size());
        for (const string& text : changed) ids.emplace(text, (int)ids.size());
        vector<vector<long long>> dist = cheapestChains(ids, original, changed, cost);

        // A prefix tree over the rule texts. finish[node] is the text that ends there, or -1.
        vector<array<int, 26>> child;
        vector<int> finish;
        buildTree(ids, child, finish);

        // best[p] is the least cost to put the first p letters right.
        int n = (int)source.size();
        vector<long long> best(n + 1, INF);
        best[0] = 0;
        for (int start = 0; start < n; start++) {
            if (best[start] >= INF) continue;
            if (source[start] == target[start]) best[start + 1] = min(best[start + 1], best[start]);
            // Walk both strings down the tree together, one letter a pass.
            int x = 0, y = 0;
            for (int stop = start + 1; stop <= n; stop++) {
                x = child[x][source[stop - 1] - 'a'];
                y = child[y][target[stop - 1] - 'a'];
                if (x < 0 || y < 0) break;
                if (finish[x] >= 0 && finish[y] >= 0) {
                    long long chain = dist[finish[x]][finish[y]];
                    if (chain < INF) best[stop] = min(best[stop], best[start] + chain);
                }
            }
        }
        return best[n] >= INF ? -1 : best[n];
    }

private:
    static constexpr long long INF = LLONG_MAX / 4;

    vector<vector<long long>> cheapestChains(unordered_map<string, int>& ids, vector<string>& original, vector<string>& changed, vector<int>& cost) {
        int m = (int)ids.size();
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
        return dist;
    }

    void buildTree(const unordered_map<string, int>& ids, vector<array<int, 26>>& child, vector<int>& finish) {
        array<int, 26> empty;
        empty.fill(-1);
        child.push_back(empty);
        finish.push_back(-1);
        for (const auto& [text, number] : ids) {
            int node = 0;
            for (char letter : text) {
                int c = letter - 'a';
                if (child[node][c] < 0) {
                    child[node][c] = (int)child.size();
                    child.push_back(empty);
                    finish.push_back(-1);
                }
                node = child[node][c];
            }
            finish[node] = number;
        }
    }
};
