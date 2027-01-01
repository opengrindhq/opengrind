#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int rootCount(vector<vector<int>>& edges, vector<vector<int>>& guesses, int k) {
        int n = (int)edges.size() + 1;
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        int answer = 0;
        for (int root = 0; root < n; root++) {
            // Walk outward from this root: whoever finds a node is its parent.
            vector<int> parent(n, -1);
            vector<bool> seen(n, false);
            seen[root] = true;
            queue<int> waiting;
            waiting.push(root);
            while (!waiting.empty()) {
                int u = waiting.front();
                waiting.pop();
                for (int w : adj[u]) {
                    if (!seen[w]) {
                        seen[w] = true;
                        parent[w] = u;
                        waiting.push(w);
                    }
                }
            }
            int correct = 0;
            for (auto& g : guesses)
                if (parent[g[1]] == g[0]) correct++;
            if (correct >= k) answer++;
        }
        return answer;
    }
};
