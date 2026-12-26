#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int magnificentSets(int n, vector<vector<int>>& edges) {
        vector<vector<int>> adj(n + 1);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        // For each piece (named by its smallest node), the most groups any one start gives.
        vector<int> best(n + 1, 0);
        for (int start = 1; start <= n; start++) {
            vector<int> dist(n + 1, -1);
            vector<int> queue;
            dist[start] = 0;
            queue.push_back(start);
            for (size_t i = 0; i < queue.size(); i++) {
                int v = queue[i];
                for (int w : adj[v]) {
                    if (dist[w] == -1) {
                        dist[w] = dist[v] + 1;
                        queue.push_back(w);
                    } else if (dist[w] == dist[v]) {
                        // An edge inside one ring closes an odd loop, so no split exists.
                        return -1;
                    }
                }
            }
            int piece = *min_element(queue.begin(), queue.end());
            int groups = dist[queue.back()] + 1;
            best[piece] = max(best[piece], groups);
        }
        int total = 0;
        for (int b : best) {
            total += b;
        }
        return total;
    }
};
