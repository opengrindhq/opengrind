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
        // A cut k puts the first k values on its left and the rest on its right, for k from n to 2n.
        // left[k]: sum of the n smallest values before the cut.
        vector<long long> left(2 * n + 1, 0);
        priority_queue<int> keep;  // the largest value held is in front
        long long low = 0;
        for (int i = 0; i < n; i++) {
            keep.push(nums[i]);
            low += nums[i];
        }
        left[n] = low;
        for (int k = n + 1; k <= 2 * n; k++) {
            int value = nums[k - 1];
            keep.push(value);
            int dropped = keep.top();
            keep.pop();
            low += value - dropped;
            left[k] = low;
        }
        // right[k]: sum of the n largest values after the cut.
        vector<long long> right(2 * n + 1, 0);
        priority_queue<int, vector<int>, greater<int>> big;  // the smallest value held is in front
        long long high = 0;
        for (int i = 2 * n; i < 3 * n; i++) {
            big.push(nums[i]);
            high += nums[i];
        }
        right[2 * n] = high;
        for (int k = 2 * n - 1; k >= n; k--) {
            int value = nums[k];
            big.push(value);
            int dropped = big.top();
            big.pop();
            high += value - dropped;
            right[k] = high;
        }
        long long best = LLONG_MAX;
        for (int k = n; k <= 2 * n; k++) {
            long long gap = left[k] - right[k];
            best = min(best, gap);
        }
        return best;
    }
};
