#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> reachableCounts(int n, vector<int>& sources, vector<int>& targets) {
        vector<vector<int>> adj(n);
        for (size_t k = 0; k < sources.size(); k++) {
            adj[sources[k]].push_back(targets[k]);
        }
        vector<int> result;
        for (int start = 0; start < n; start++) {
            vector<bool> seen(n, false);
            seen[start] = true;
            queue<int> queue;
            queue.push(start);
            int count = 0;
            while (!queue.empty()) {
                int node = queue.front();
                queue.pop();
                count++;
                for (int nxt : adj[node]) {
                    if (!seen[nxt]) {
                        seen[nxt] = true;
                        queue.push(nxt);
                    }
                }
            }
            result.push_back(count);
        }
        return result;
    }
};
