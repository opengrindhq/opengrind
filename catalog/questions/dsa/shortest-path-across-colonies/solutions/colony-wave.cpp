#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int shortestPath(int colonies, int houses, vector<vector<int>>& paths, int sourceColony, int sourceHouse, int targetColony, int targetHouse) {
        int total = colonies * houses;
        vector<vector<int>> adj(total);
        for (auto& p : paths) {
            adj[p[0] * houses + p[1]].push_back(p[2] * houses + p[3]);
        }
        int start = sourceColony * houses + sourceHouse;
        int goal = targetColony * houses + targetHouse;
        vector<int> dist(total, -1);
        vector<bool> opened(colonies, false);
        dist[start] = 0;
        queue<int> q;
        q.push(start);
        while (!q.empty()) {
            int v = q.front();
            q.pop();
            if (v == goal) return dist[v];
            int d = dist[v];
            int c = v / houses, h = v % houses;
            vector<int> nxt = adj[v];
            if (h == houses - 1 && c + 1 < colonies) nxt.push_back(v + 1);
            if (h == 0 && c > 0) nxt.push_back(v - 1);
            if (!opened[c]) {
                opened[c] = true;
                for (int u = c * houses; u < (c + 1) * houses; u++) nxt.push_back(u);
            }
            for (int u : nxt) {
                if (dist[u] == -1) {
                    dist[u] = d + 1;
                    q.push(u);
                }
            }
        }
        return -1;
    }
};
