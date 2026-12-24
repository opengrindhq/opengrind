#include <vector>
using namespace std;

class Solution {
public:
    bool hasCycle(vector<vector<int>>& adj) {
        int n = adj.size();
        vector<int> inCount(n, 0);
        for (const auto& targets : adj)
            for (int v : targets) inCount[v]++;
        vector<int> queue;
        for (int u = 0; u < n; u++)
            if (inCount[u] == 0) queue.push_back(u);
        for (size_t head = 0; head < queue.size(); head++) {
            int u = queue[head];
            for (int v : adj[u])
                if (--inCount[v] == 0) queue.push_back(v);
        }
        return queue.size() < (size_t)n;
    }
};
