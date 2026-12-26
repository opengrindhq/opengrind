#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumScore(vector<int>& nums, int k) {
        int n = (int)nums.size();
        long long best = 0;
        for (int left = 0; left <= k; left++) {
            long long low = nums[left];
            for (int i = left; i < k; i++) {
                low = min(low, (long long)nums[i]);
            }
            for (int right = k; right < n; right++) {
                low = min(low, (long long)nums[right]);
                long long width = right - left + 1;
                long long score = low * width;
                best = max(best, score);
            }
        }
        return (int)best;
    }
};
