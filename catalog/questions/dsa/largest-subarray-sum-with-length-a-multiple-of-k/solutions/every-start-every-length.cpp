#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxSubarraySum(vector<int>& nums, int k) {
        int n = nums.size();
        vector<long long> prefix(n + 1, 0);
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];
        long long best = LLONG_MIN;
        for (int start = 0; start < n; start++) {
            for (int end = start + k; end <= n; end += k) {
                long long total = prefix[end] - prefix[start];
                best = max(best, total);
            }
        }
        return best;
    }
};
