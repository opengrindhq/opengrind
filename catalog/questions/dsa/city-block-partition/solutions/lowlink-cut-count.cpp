#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int criticalBlocks(string top, string bottom) {
        int n = top.size();
        int total = 2 * n;
        vector<bool> isOpen(total);
        for (int c = 0; c < n; c++) {
            isOpen[c] = top[c] == '.';
            isOpen[n + c] = bottom[c] == '.';
        }
        int start = -1;
        for (int v = 0; v < total; v++) {
            if (isOpen[v]) { start = v; break; }
        }
        if (start < 0) return 0;
        vector<vector<int>> adj(total);
        for (int v = 0; v < total; v++) {
            if (!isOpen[v]) continue;
            int c = v % n;
            int partner = v < n ? v + n : v - n;
            if (isOpen[partner]) adj[v].push_back(partner);
            if (c > 0 && isOpen[v - 1]) adj[v].push_back(v - 1);
            if (c < n - 1 && isOpen[v + 1]) adj[v].push_back(v + 1);
        }
        vector<int> disc(total, -1), low(total, -1), parent(total, -1), cuts(total, 0), nxt(total, 0);
        vector<int> path;
        disc[start] = low[start] = 0;
        int timer = 1;
        int reach;  // the low worked out at this step
        path.push_back(start);
        while (!path.empty()) {
            int v = path.back();
            if (nxt[v] < (int)adj[v].size()) {
                int w = adj[v][nxt[v]++];
                if (disc[w] == -1) {
                    parent[w] = v;
                    disc[w] = low[w] = reach = timer++;
                    path.push_back(w);
                } else if (w != parent[v]) {
                    low[v] = reach = min(low[v], disc[w]);
                }
            } else {
                path.pop_back();
                int p = parent[v];
                if (p != -1) {
                    if (low[v] >= disc[p]) cuts[p]++;
                    low[p] = reach = min(low[p], low[v]);
                }
            }
        }
        int count = 0;
        for (int v = 0; v < total; v++) {
            if (isOpen[v]) {
                int pieces = parent[v] == -1 ? cuts[v] : cuts[v] + 1;
                if (pieces == 3) count++;
            }
        }
        return count;
    }
};
