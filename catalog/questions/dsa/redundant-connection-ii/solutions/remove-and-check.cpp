#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findRedundantDirectedConnection(vector<vector<int>>& edges) {
        int n = edges.size();
        for (int skip = n - 1; skip >= 0; skip--) {
            // Build the graph without this edge.
            vector<int> parentCount(n + 1, 0);
            vector<vector<int>> children(n + 1);
            for (int index = 0; index < n; index++) {
                if (index != skip) {
                    int u = edges[index][0], v = edges[index][1];
                    parentCount[v]++;
                    children[u].push_back(v);
                }
            }
            // A rooted tree: nobody has two parents, one node has none, and it reaches every node.
            vector<int> crowded, roots;
            for (int node = 1; node <= n; node++) {
                if (parentCount[node] > 1) crowded.push_back(node);
                if (parentCount[node] == 0) roots.push_back(node);
            }
            vector<int> reached;
            if (crowded.empty() && roots.size() == 1) {
                vector<int> stack = {roots[0]};
                while (!stack.empty()) {
                    int node = stack.back();
                    stack.pop_back();
                    reached.push_back(node);
                    stack.insert(stack.end(), children[node].begin(), children[node].end());
                }
            }
            if ((int)reached.size() == n) {
                return edges[skip];
            }
        }
        return {};
    }
};
