#include <vector>

using namespace std;

class Solution {
public:
    long long countPairs(int n, vector<vector<int>>& edges) {
        vector<vector<int>> adj(n);
        for (const auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }

        vector<bool> visited(n, false);
        long long unreachablePairs = 0;
        long long remainingNodes = n;

        for (int i = 0; i < n; i++) {
            if (!visited[i]) {
                visited[i] = true;
                vector<int> group;
                vector<int> stack = {i};
                while (!stack.empty()) {
                    int node = stack.back();
                    stack.pop_back();
                    group.push_back(node);
                    for (int neighbor : adj[node]) {
                        if (!visited[neighbor]) {
                            visited[neighbor] = true;
                            stack.push_back(neighbor);
                        }
                    }
                }
                long long componentSize = group.size();
                remainingNodes -= componentSize;
                // Pairs with groups found earlier were counted then, so multiply by the nodes still left.
                long long newPairs = componentSize * remainingNodes;
                unreachablePairs += newPairs;
            }
        }
        return unreachablePairs;
    }
};
