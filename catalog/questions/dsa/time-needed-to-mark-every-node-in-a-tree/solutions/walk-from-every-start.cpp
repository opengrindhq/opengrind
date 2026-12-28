#include <algorithm>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> timeTaken(vector<vector<int>>& edges) {
        int n = edges.size() + 1;
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        // Stepping into a node costs one step if its number is odd and two if it is even.
        vector<int> cost(n);
        for (int v = 0; v < n; v++) cost[v] = (v % 2) ? 1 : 2;
        vector<int> times;
        for (int start = 0; start < n; start++) {
            vector<int> marked(n, -1);
            marked[start] = 0;
            std::queue<int> queue;
            queue.push(start);
            int last = 0;
            while (!queue.empty()) {
                int v = queue.front();
                queue.pop();
                last = max(last, marked[v]);
                for (int w : adj[v]) {
                    if (marked[w] < 0) {
                        marked[w] = marked[v] + cost[w];
                        queue.push(w);
                    }
                }
            }
            times.push_back(last);
        }
        return times;
    }
};
