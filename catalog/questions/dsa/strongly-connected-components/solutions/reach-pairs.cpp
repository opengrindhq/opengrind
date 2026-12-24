#include <vector>
using namespace std;

class Solution {
public:
    int countStrongComponents(int n, vector<vector<int>>& edges) {
        adj.assign(n, {});
        for (auto& e : edges) adj[e[0]].push_back(e[1]);
        vector<vector<bool>> reach;
        for (int v = 0; v < n; v++) reach.push_back(reachableFrom(v, n));
        vector<int> group(n, -1);
        int count = 0;
        for (int v = 0; v < n; v++) {
            if (group[v] != -1) continue;
            count++;
            vector<int> members;
            for (int u = 0; u < n; u++) {
                if (group[u] == -1 && reach[v][u] && reach[u][v]) {
                    group[u] = count;
                    members.push_back(u);
                }
            }
        }
        return count;
    }

private:
    vector<vector<int>> adj;

    vector<bool> reachableFrom(int start, int n) {
        vector<bool> seen(n, false);
        seen[start] = true;
        vector<int> stack = {start};
        while (!stack.empty()) {
            int v = stack.back();
            stack.pop_back();
            for (int to : adj[v]) {
                if (!seen[to]) {
                    seen[to] = true;
                    stack.push_back(to);
                }
            }
        }
        return seen;
    }
};
