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
        vector<int> dist(total, -1);  // fewest seconds to each house; -1 means no time yet
        vector<bool> opened(colonies, false);
        dist[start] = 0;
        queue<int> q;
        q.push(start);
        while (!q.empty()) {
            int v = q.front();
            q.pop();
            int c = v / houses, h = v % houses;
            int d = dist[v];
            if (v == goal) return d;
            vector<int> moves = adj[v];  // the houses to try from here
            if (h == houses - 1 && c + 1 < colonies) moves.push_back(v + 1);
            if (h == 0 && c > 0) moves.push_back(v - 1);
            if (!opened[c]) {
                // The first house taken here gives the whole colony its time, once.
                opened[c] = true;
                for (int u = c * houses; u < (c + 1) * houses; u++) moves.push_back(u);
            }
            int after = d + 1;
            for (int u : moves) {
                if (dist[u] == -1) {
                    dist[u] = after;
                    q.push(u);
                }
            }
        }
        return -1;
    }
};
