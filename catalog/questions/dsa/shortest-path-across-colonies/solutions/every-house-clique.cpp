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
        for (int colony = 0; colony < colonies; colony++) {
            int first = colony * houses, last = first + houses - 1;
            for (int v = first; v <= last; v++) {
                for (int u = first; u <= last; u++) {
                    if (u != v) adj[v].push_back(u);
                }
            }
            if (colony + 1 < colonies) {
                adj[last].push_back(last + 1);
                adj[last + 1].push_back(last);
            }
        }
        int start = sourceColony * houses + sourceHouse;
        int goal = targetColony * houses + targetHouse;
        vector<int> dist(total, -1);  // fewest seconds to each house; -1 means no time yet
        dist[start] = 0;
        queue<int> q;
        q.push(start);
        while (!q.empty()) {
            int v = q.front();
            q.pop();
            int c = v / houses, h = v % houses;  // v is house h of colony c
            int d = dist[v];
            const vector<int>& moves = adj[v];
            if (v == goal) return d;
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
