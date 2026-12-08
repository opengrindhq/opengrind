#include <vector>
using namespace std;

class Solution {
public:
    int minimumSumSubarray(vector<int>& nums, int l, int r) {
        int n = nums.size();
        vector<long long> total(n + 1, 0);
        for (int i = 0; i < n; i++) {
            total[i + 1] = total[i] + nums[i];
        }
        long long best = -1;
        for (int start = 0; start < n; start++) {
            for (int len = l; len <= r && start + len <= n; len++) {
                long long s = total[start + len] - total[start];
                if (s > 0 && (best == -1 || s < best)) {
                    best = s;
                }
            }
        }
        return (int)best;
    }
};
