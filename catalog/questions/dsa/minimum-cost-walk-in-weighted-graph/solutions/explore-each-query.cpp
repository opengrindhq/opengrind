#include <vector>
using namespace std;

class Solution {
public:
    vector<int> minimumCost(int n, vector<vector<int>>& edges, vector<vector<int>>& query) {
        // Every weight is below 2^17, so ANDing a weight into 17 set bits gives that weight.
        const int allBits = (1 << 17) - 1;
        vector<vector<int>> adj(n);
        for (auto &e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        vector<int> answers;
        for (auto &q : query) {
            int s = q[0], t = q[1];
            // Find everything reachable from s, again for each query.
            vector<bool> seen(n, false);
            seen[s] = true;
            vector<int> stack = {s};
            while (!stack.empty()) {
                int x = stack.back();
                stack.pop_back();
                for (int y : adj[x]) {
                    if (!seen[y]) {
                        seen[y] = true;
                        stack.push_back(y);
                    }
                }
            }
            if (!seen[t]) {
                answers.push_back(-1);
                continue;
            }
            // A walk can use every link in the reachable piece, and each one can only clear bits.
            int cost = allBits;
            for (auto &e : edges) {
                int u = e[0], w = e[2];
                if (seen[u]) cost &= w;
            }
            answers.push_back(cost);
        }
        return answers;
    }
};
