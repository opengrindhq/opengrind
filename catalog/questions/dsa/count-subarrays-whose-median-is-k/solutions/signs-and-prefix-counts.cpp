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
        // k is the median of a subarray exactly when the signs in it add up to 0 or 1.
        vector<int> prefix(n + 1, 0);
        for (int i = 0; i < n; i++) {
            prefix[i + 1] = prefix[i] + (nums[i] > k ? 1 : 0) - (nums[i] < k ? 1 : 0);
        }
        // Prefix sums lie between -n and n, so shift them by n + 1 to index an array.
        int offset = n + 1;
        vector<long long> leftCount(2 * n + 3, 0);
        for (int left = 0; left <= pos; left++) {
            leftCount[prefix[left] + offset]++;
        }
        long long total = 0;
        for (int end = pos + 1; end <= n; end++) {
            total += leftCount[prefix[end] + offset] + leftCount[prefix[end] - 1 + offset];
        }
        return total;
    }
};
