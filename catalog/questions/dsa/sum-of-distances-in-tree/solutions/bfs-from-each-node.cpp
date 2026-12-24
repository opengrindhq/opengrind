#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sumOfDistancesInTree(int n, vector<vector<int>>& edges) {
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        vector<int> answer;
        for (int start = 0; start < n; start++) {
            vector<int> dist(n, -1);
            dist[start] = 0;
            std::queue<int> queue;
            queue.push(start);
            int total = 0;
            while (!queue.empty()) {
                int u = queue.front();
                queue.pop();
                total += dist[u];
                for (int v : adj[u]) {
                    if (dist[v] < 0) {
                        dist[v] = dist[u] + 1;
                        queue.push(v);
                    }
                }
            }
            answer.push_back(total);
        }
        return answer;
    }
};
