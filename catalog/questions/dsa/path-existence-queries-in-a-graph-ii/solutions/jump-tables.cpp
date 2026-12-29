#include <vector>
using namespace std;

class Solution {
public:
    vector<int> pathLengths(vector<int>& nums, int maxDiff, vector<vector<int>>& queries) {
        int n = nums.size();
        int levels = 1;
        while ((1 << levels) <= n) levels++;
        // far[i] is the last node one edge can reach from i. Values are sorted, so that is a run.
        vector<int> far(n);
        int j = 0;
        for (int i = 0; i < n; i++) {
            if (j < i) j = i;
            int limit = nums[i] + maxDiff;
            while (j + 1 < n && nums[j + 1] <= limit) j++;
            far[i] = j;
        }
        // up[k][i] is where 2^k farthest jumps from i land.
        vector<vector<int>> up(levels, vector<int>(n));
        up[0] = far;
        for (int level = 1; level < levels; level++) {
            vector<int>& prev = up[level - 1];
            for (int i = 0; i < n; i++) up[level][i] = prev[prev[i]];
        }
        // Neighbours share a group exactly when one edge joins them.
        vector<int> group(n, 0);
        for (int i = 1; i < n; i++)
            group[i] = far[i - 1] >= i ? group[i - 1] : group[i - 1] + 1;
        vector<int> answers;
        for (auto& q : queries) {
            int u = q[0], v = q[1];
            if (u > v) swap(u, v);
            if (u == v) { answers.push_back(0); continue; }
            if (group[u] != group[v]) { answers.push_back(-1); continue; }
            int cur = u, steps = 0;
            for (int k = levels - 1; k >= 0; k--) {
                int size = 1 << k;
                int landing = up[k][cur];
                // Jump only while it stops before v. One more jump then reaches v.
                if (landing < v) { cur = landing; steps += size; }
            }
            answers.push_back(steps + 1);
        }
        return answers;
    }
};
