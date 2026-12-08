#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> dataTransferOrder(vector<int>& values, vector<int>& parents, vector<vector<int>>& queries) {
        int n = values.size();
        vector<vector<int>> adj(n);
        for (int child = 0; child < n; child++) {
            int parent = parents[child];
            if (parent >= 0) {
                adj[child].push_back(parent);
                adj[parent].push_back(child);
            }
        }
        for (auto& nbrs : adj) {
            sort(nbrs.begin(), nbrs.end(), [&](int a, int b) { return values[a] < values[b]; });
        }
        vector<vector<int>> orders(n);
        vector<int> answers;
        for (auto& q : queries) {
            int start = q[0], k = q[1];
            if (orders[start].empty()) {
                vector<pair<int, int>> stack = {{start, -1}};
                while (!stack.empty()) {
                    int node = stack.back().first, cameFrom = stack.back().second;
                    stack.pop_back();
                    orders[start].push_back(values[node]);
                    for (int i = (int)adj[node].size() - 1; i >= 0; i--) {
                        int nxt = adj[node][i];
                        if (nxt != cameFrom) stack.push_back({nxt, node});
                    }
                }
            }
            answers.push_back(orders[start][k - 1]);
        }
        return answers;
    }
};
