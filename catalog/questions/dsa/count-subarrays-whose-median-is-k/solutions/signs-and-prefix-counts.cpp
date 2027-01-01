#include <vector>
using namespace std;

class Solution {
public:
    long long countSubarrays(vector<int>& nums, int k) {
        int n = nums.size();
        int pos = 0;
        while (nums[pos] != k) {
            pos++;
        }
        // Each value above k counts +1, each below k counts -1, and k itself counts 0.
        // balance[i] is the total of the first i signs.
        vector<int> balance(n + 1, 0);
        int total = 0;
        for (int i = 0; i < n; i++) {
            int sign = 0;
            if (nums[i] > k) {
                sign = 1;
            } else if (nums[i] < k) {
                sign = -1;
            }
            total += sign;
            balance[i + 1] = total;
        }
        // A subarray that holds k starts at or before pos. Count the totals just before those starts.
        // Totals lie between -n and n, so shift them by n + 1 to use them as places in an array.
        int offset = n + 1;
        vector<int> starts(2 * n + 2, 0);
        for (int left = 0; left <= pos; left++) {
            int before = balance[left];
            int times = starts[before + offset] + 1;
            starts[before + offset] = times;
        }
        // k is the median exactly when the signs inside add up to 0 or 1, so the total before is now or now - 1.
        long long count = 0;
        for (int right = pos; right < n; right++) {
            int now = balance[right + 1];
            int less = now - 1;
            int zeros = starts[now + offset];
            int ones = starts[less + offset];
            count += zeros + ones;
        }
        return count;
    }
};
