#include <vector>
using namespace std;

class Solution {
public:
    vector<int> pathLengths(vector<int>& nums, int maxDiff, vector<vector<int>>& queries) {
        int n = nums.size();
        int levels = 1;
        while ((1 << levels) <= n) levels++;
        vector<int> far(n);
        int j = 0;
        for (int i = 0; i < n; i++) {
            if (j < i) j = i;
            while (j + 1 < n && nums[j + 1] - nums[i] <= maxDiff) j++;
            far[i] = j;
        }
        vector<vector<int>> up(levels, vector<int>(n));
        up[0] = far;
        for (int k = 1; k < levels; k++)
            for (int i = 0; i < n; i++) up[k][i] = up[k - 1][up[k - 1][i]];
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
                if (up[k][cur] < v) { cur = up[k][cur]; steps += 1 << k; }
            }
            answers.push_back(steps + 1);
        }
        return answers;
    }
};
