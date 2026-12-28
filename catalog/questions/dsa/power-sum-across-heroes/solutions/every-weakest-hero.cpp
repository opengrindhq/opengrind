#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    static constexpr long long MOD = 1000000007LL;

    long long powerOfTwo(int exponent) {
        long long result = 1, base = 2;
        for (; exponent > 0; exponent /= 2) {
            if (exponent % 2 == 1) result = result * base % MOD;
            base = base * base % MOD;
        }
        return result;
    }

public:
    int sumOfPower(vector<int>& nums) {
        vector<long long> values(nums.begin(), nums.end());
        sort(values.begin(), values.end());
        long long total = 0;
        for (int i = 0; i < (int)values.size(); i++) {
            long long top = values[i];
            long long square = top * top % MOD;
            long long added = square * top % MOD;  // the group of this hero alone
            total = (total + added) % MOD;
            for (int j = 0; j < i; j++) {
                long long weakest = values[j];
                int between = i - j - 1;
                long long ways = powerOfTwo(between);  // each hero between them is in or out
                added = square * weakest % MOD * ways % MOD;
                total = (total + added) % MOD;
            }
        }
        return (int)total;
    }
};
