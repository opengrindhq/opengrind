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
            // How many good subsequences end one below x and one above it, and their totals.
            long long low = cnt[i - 1];
            long long high = cnt[i + 1];
            long long lowTotal = tot[i - 1];
            long long highTotal = tot[i + 1];
            // Each one that x joins keeps its old sum and gains x.
            long long fromLow = lowTotal + x * low;
            long long fromHigh = highTotal + x * high;
            // The new element alone counts too.
            long long ways = 1 + low + high;
            long long sums = (x + fromLow + fromHigh) % MOD;
            cnt[i] = (cnt[i] + ways) % MOD;
            tot[i] = (tot[i] + sums) % MOD;
            answer = (answer + sums) % MOD;
        }
        return (int)answer;
    }
};
