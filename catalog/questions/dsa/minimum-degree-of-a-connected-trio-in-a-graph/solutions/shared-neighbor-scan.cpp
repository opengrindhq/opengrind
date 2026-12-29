#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minTrioDegree(int n, vector<vector<int>>& edges) {
        vector<vector<int>> byDegree(n + 1);
        vector<vector<bool>> linked(n + 1, vector<bool>(n + 1, false));
        for (auto& e : edges) {
            byDegree[e[0]].push_back(e[1]);
            byDegree[e[1]].push_back(e[0]);
            linked[e[0]][e[1]] = linked[e[1]][e[0]] = true;
        }
        vector<int> deg(n + 1);
        for (int i = 0; i <= n; i++) deg[i] = byDegree[i].size();
        // Neighbors sorted by degree: the first one that also touches the other end is the cheapest third node.
        for (auto& list : byDegree)
            sort(list.begin(), list.end(), [&](int a, int b) { return deg[a] < deg[b]; });
        int best = -1;
        for (auto& e : edges) {
            int u = e[0], v = e[1];
            int third = 0;  // nodes start at 1, so 0 means no third node yet
            for (int w : byDegree[u]) {
                if (linked[v][w]) {
                    third = w;
                    break;
                }
            }
            if (third != 0) {
                int total = deg[u] + deg[v] + deg[third];
                // The three edges inside the trio are each in the total twice.
                int d = total - 6;
                if (best == -1 || d < best) best = d;
            }
        }
        return best;
    }
};
