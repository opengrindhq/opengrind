#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findRedundantConnection(vector<vector<int>>& edges) {
        int n = edges.size();
        for (int skip = n - 1; skip >= 0; skip--) {
            // Build the graph without this edge, then check that every node is still reachable from node 1.
            vector<vector<int>> adjacency(n + 1);
            for (int index = 0; index < n; index++) {
                if (index != skip) {
                    int a = edges[index][0], b = edges[index][1];
                    adjacency[a].push_back(b);
                    adjacency[b].push_back(a);
                }
            }
            unordered_set<int> seen = {1};
            vector<int> stack = {1};
            while (!stack.empty()) {
                int node = stack.back();
                stack.pop_back();
                for (int nxt : adjacency[node]) {
                    if (!seen.count(nxt)) {
                        seen.insert(nxt);
                        stack.push_back(nxt);
                    }
                }
            }
            if ((int)seen.size() == n) {
                return edges[skip];
            }
        }
        return {};
    }
};
