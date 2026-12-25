#include <vector>
using namespace std;

class Solution {
    // Reads the digits from the back, so leading zeros never appear.
    long long reverse(long long x) {
        long long reversed = 0;
        while (x > 0) {
            reversed = reversed * 10 + x % 10;
            x /= 10;
        }
        return reversed;
    }

public:
    int countNicePairs(vector<int>& nums) {
        const long long MOD = 1000000007LL;
        long long total = 0;
        int n = nums.size();
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                long long left = nums[i] + reverse(nums[j]);
                long long right = nums[j] + reverse(nums[i]);
                if (left == right) total++;
            }
        }
        return (int)(total % MOD);
    }
};
