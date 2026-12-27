#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    static constexpr long long MOD = 1000000007LL;

    long long powerOfTwo(int exponent) {
        long long result = 1, base = 2;
        while (exponent > 0) {
            if (exponent & 1) result = result * base % MOD;
            base = base * base % MOD;
            exponent >>= 1;
        }
        return result;
    }

public:
    int sumSubseqWidths(vector<int>& nums) {
        sort(nums.begin(), nums.end());
        int n = nums.size();
        long long total = 0;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                int low = nums[i], high = nums[j];
                long long width = high - low;
                int between = j - i - 1;
                long long ways = powerOfTwo(between);  // each value between them is in or out
                long long added = width * ways;
                total = (total + added) % MOD;
            }
        }
        return (int)total;
    }
};
