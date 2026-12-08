#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maximumSum(vector<int>& nums) {
        int n = nums.size();
        vector<int> kernel(n + 1);
        for (int i = 0; i <= n; i++) kernel[i] = i;
        for (int d = 2; d * d <= n; d++) {
            int sq = d * d;
            for (int m = sq; m <= n; m += sq) {
                while (kernel[m] % sq == 0) kernel[m] /= sq;
            }
        }
        vector<long long> sums(n + 1, 0);
        for (int i = 1; i <= n; i++) sums[kernel[i]] += nums[i - 1];
        return *max_element(sums.begin(), sums.end());
    }
};
