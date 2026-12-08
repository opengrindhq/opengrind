#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> shortestDistances(int n, vector<vector<int>>& edges) {
        vector<vector<int>> neighbors(n);
        for (auto& e : edges) {
            neighbors[e[0]].push_back(e[1]);
            neighbors[e[1]].push_back(e[0]);
        }
        vector<int> dist(n, -1);
        dist[0] = 0;
        queue<int> q;
        q.push(0);
        while (!q.empty()) {
            int node = q.front();
            q.pop();
            for (int nxt : neighbors[node]) {
                if (dist[nxt] == -1) {
                    dist[nxt] = dist[node] + 1;
                    q.push(nxt);
                }
            }
        }
        return dist;
    }
};
