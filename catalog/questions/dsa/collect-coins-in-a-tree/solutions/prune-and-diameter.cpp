#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int collectCoins(vector<int>& coins, vector<vector<int>>& edges) {
        int n = coins.size();
        if (find(coins.begin(), coins.end(), 1) == coins.end()) return 0;
        vector<vector<int>> adj(n);
        vector<int> deg(n, 0);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
            deg[e[0]]++;
            deg[e[1]]++;
        }
        vector<bool> alive(n, true);
        vector<int> stack;
        for (int i = 0; i < n; i++) {
            if (deg[i] <= 1 && coins[i] == 0) stack.push_back(i);
        }
        while (!stack.empty()) {
            int u = stack.back();
            stack.pop_back();
            alive[u] = false;
            for (int v : adj[u]) {
                if (alive[v]) {
                    deg[v]--;
                    if (deg[v] == 1 && coins[v] == 0) stack.push_back(v);
                }
            }
        }
        int start = -1, count = 0;
        for (int i = 0; i < n; i++) {
            if (alive[i]) {
                if (start < 0) start = i;
                count++;
            }
        }
        auto farthest = [&](int src, int& dist) -> int {
            vector<int> d(n, -1);
            vector<int> q{src};
            d[src] = 0;
            for (size_t h = 0; h < q.size(); h++) {
                int x = q[h];
                for (int y : adj[x]) {
                    if (alive[y] && d[y] < 0) {
                        d[y] = d[x] + 1;
                        q.push_back(y);
                    }
                }
            }
            dist = d[q.back()];
            return q.back();
        };
        int dist = 0;
        int a = farthest(start, dist);
        int diameter = 0;
        farthest(a, diameter);
        return 2 * (count - 1) - diameter;
    }
};
