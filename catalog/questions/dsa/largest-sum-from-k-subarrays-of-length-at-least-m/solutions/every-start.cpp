#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSum(vector<int>& nums, int k, int m) {
        int n = nums.size();
        const long long NEG = -(1LL << 60);
        vector<long long> pre(n + 1, 0);
        for (int i = 0; i < n; i++) pre[i + 1] = pre[i] + nums[i];
        // total[j][i]: the best total of exactly j subarrays inside the first i elements.
        vector<vector<long long>> total(k + 1, vector<long long>(n + 1, NEG));
        fill(total[0].begin(), total[0].end(), 0);
        for (int j = 1; j <= k; j++) {
            for (int i = j * m; i <= n; i++) {
                // The last subarray ends at element i and starts right after the first s elements.
                vector<long long> tries;
                for (int s = (j - 1) * m; s <= i - m; s++)
                    tries.push_back(total[j - 1][s] + pre[i] - pre[s]);
                long long take = *max_element(tries.begin(), tries.end());
                long long skip = total[j][i - 1];
                total[j][i] = max(skip, take);
            }
        }
        return (int)total[k][n];
    }
};
