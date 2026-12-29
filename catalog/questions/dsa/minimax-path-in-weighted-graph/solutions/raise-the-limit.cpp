#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minMaxPath(int n, vector<vector<int>>& edges, int source, int target) {
        vector<vector<int>> ordered = edges;
        sort(ordered.begin(), ordered.end(),
             [](const vector<int>& p, const vector<int>& q) { return p[2] < q[2]; });
        for (size_t k = 0; k < ordered.size(); k++) {
            int limit = ordered[k][2];
            // Search again from the source, over the edges up to this one in weight order.
            vector<vector<int>> neighbours(n);
            for (size_t i = 0; i <= k; i++) {
                neighbours[ordered[i][0]].push_back(ordered[i][1]);
                neighbours[ordered[i][1]].push_back(ordered[i][0]);
            }
            vector<bool> seen(n, false);
            seen[source] = true;
            vector<int> queue = {source};
            for (size_t head = 0; head < queue.size(); head++) {
                for (int v : neighbours[queue[head]]) {
                    if (!seen[v]) {
                        seen[v] = true;
                        queue.push_back(v);
                    }
                }
            }
            if (seen[target]) return limit;
        }
        return -1;
    }
};
