#include <vector>
using namespace std;

class Solution {
    static const long long MOD = 1000000007LL;
    long long result = 0;

    void extend(int m, int k, vector<int>& nums, int picked, long long powerSum, long long product) {
        if (picked == m) {
            int ones = __builtin_popcountll(powerSum);
            if (ones == k) result = (result + product) % MOD;
            return;
        }
        for (int position = 0; position < (int)nums.size(); position++)
            extend(m, k, nums, picked + 1, powerSum + (1LL << position), product * nums[position] % MOD);
    }

public:
    int magicalProductSum(int m, int k, vector<int>& nums) {
        result = 0;
        extend(m, k, nums, 0, 0, 1);
        return (int)result;
    }
};
