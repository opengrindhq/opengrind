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
        long long running = 0;  // the weakest strength of every group of the heroes so far, added up
        for (long long v : values) {
            long long square = v * v % MOD;
            long long weakestSum = (running + v) % MOD;  // v joins each of those groups, or stands alone
            long long added = square * weakestSum % MOD;
            total = (total + added) % MOD;
            running = (2 * running + v) % MOD;
        }
        return (int)total;
    }
};
