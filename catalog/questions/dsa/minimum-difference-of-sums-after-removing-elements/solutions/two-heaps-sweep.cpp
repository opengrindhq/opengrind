#include <algorithm>
#include <climits>
#include <functional>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    long long minimumDifference(vector<int>& nums) {
        int n = nums.size() / 3;
        vector<long long> left(2 * n + 1, 0), right(2 * n + 1, 0);
        priority_queue<int> keep;
        long long total = 0;
        for (int i = 0; i < n; i++) {
            keep.push(nums[i]);
            total += nums[i];
        }
        left[n] = total;
        for (int k = n; k < 2 * n; k++) {
            keep.push(nums[k]);
            total += nums[k] - keep.top();
            keep.pop();
            left[k + 1] = total;
        }
        priority_queue<int, vector<int>, greater<int>> big;
        total = 0;
        for (int i = 2 * n; i < 3 * n; i++) {
            big.push(nums[i]);
            total += nums[i];
        }
        right[2 * n] = total;
        for (int k = 2 * n - 1; k >= n; k--) {
            big.push(nums[k]);
            total += nums[k] - big.top();
            big.pop();
            right[k] = total;
        }
        long long best = LLONG_MAX;
        for (int k = n; k <= 2 * n; k++) best = min(best, left[k] - right[k]);
        return best;
    }
};
