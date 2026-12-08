#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int sumOfGoodSubsequences(vector<int>& nums) {
        const long long MOD = 1000000007LL;
        int top = *max_element(nums.begin(), nums.end()) + 2;
        // Index v + 1 holds value v, so the neighbours v - 1 and v + 1 always have a cell.
        vector<long long> cnt(top + 2, 0);  // good subsequences that end with each value
        vector<long long> tot(top + 2, 0);  // their total sum
        long long answer = 0;
        for (int x : nums) {
            int i = x + 1;
            // The new element alone, plus every good subsequence it can extend.
            long long ways = 1 + cnt[i - 1] + cnt[i + 1];
            // Each extended subsequence gains x in its sum.
            long long sums = (x + tot[i - 1] + (long long)x * cnt[i - 1] + tot[i + 1] + (long long)x * cnt[i + 1]) % MOD;
            cnt[i] = (cnt[i] + ways) % MOD;
            tot[i] = (tot[i] + sums) % MOD;
            answer = (answer + sums) % MOD;
        }
        return (int)answer;
    }
};
