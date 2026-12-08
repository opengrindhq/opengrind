#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int sumOfPower(vector<int>& nums) {
        const long long MOD = 1000000007LL;
        vector<long long> values(nums.begin(), nums.end());
        sort(values.begin(), values.end());
        long long total = 0;
        long long running = 0;  // weaker heroes' strengths, weighted by 2 to the power of the gap
        for (long long v : values) {
            long long square = v % MOD * (v % MOD) % MOD;
            total = (total + square * ((v + running) % MOD)) % MOD;
            running = (2 * running + v) % MOD;
        }
        return (int)total;
    }
};
