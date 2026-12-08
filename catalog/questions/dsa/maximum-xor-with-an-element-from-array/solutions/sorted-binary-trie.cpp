#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maximizeXor(vector<int>& nums, vector<vector<int>>& queries) {
        const int BITS = 30;  // every value is below 2^30
        vector<int> sorted = nums;
        sort(sorted.begin(), sorted.end());
        vector<int> order(queries.size());
        iota(order.begin(), order.end(), 0);
        sort(order.begin(), order.end(), [&](int a, int b) { return queries[a][1] < queries[b][1]; });
        // Children of node t are at 2t (bit 0) and 2t + 1 (bit 1); 0 means no child.
        vector<int> child(2 * ((size_t)sorted.size() * BITS + 2), 0);
        int nodes = 1, added = 0;
        vector<int> answer(queries.size(), -1);
        for (int qi : order) {
            int x = queries[qi][0], limit = queries[qi][1];
            while (added < (int)sorted.size() && sorted[added] <= limit) {
                int v = sorted[added++];
                int t = 1;
                for (int b = BITS - 1; b >= 0; b--) {
                    int k = 2 * t + ((v >> b) & 1);
                    if (child[k] == 0) child[k] = ++nodes;
                    t = child[k];
                }
            }
            if (added == 0) continue;
            int t = 1, best = 0;
            for (int b = BITS - 1; b >= 0; b--) {
                int want = ((x >> b) & 1) ^ 1;
                if (child[2 * t + want]) {
                    best |= 1 << b;
                    t = child[2 * t + want];
                } else {
                    t = child[2 * t + (want ^ 1)];
                }
            }
            answer[qi] = best;
        }
        return answer;
    }
};
