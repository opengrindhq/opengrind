#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> criticalConnections(int n, vector<vector<int>>& connections) {
        vector<vector<int>> result;
        for (int index = 0; index < (int)connections.size(); index++) {
            int a = connections[index][0], b = connections[index][1];
            // Build the network without this one link.
            vector<vector<int>> graph(n);
            for (int other = 0; other < (int)connections.size(); other++) {
                if (other != index) {
                    int x = connections[other][0], y = connections[other][1];
                    graph[x].push_back(y);
                    graph[y].push_back(x);
                }
            }
            // Search from server 0; if some server is never reached, this link is critical.
            unordered_set<int> reached = {0};
            vector<int> stack = {0};
            while (!stack.empty()) {
                int u = stack.back();
                stack.pop_back();
                for (int v : graph[u]) {
                    if (!reached.count(v)) {
                        reached.insert(v);
                        stack.push_back(v);
                    }
                }
            }
            if ((int)reached.size() < n) {
                result.push_back({a, b});
            }
        }
        return result;
    }
};
