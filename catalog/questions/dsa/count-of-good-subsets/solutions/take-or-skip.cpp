#include <vector>
using namespace std;

class Solution {
    static const int MOD = 1000000007;
    const vector<int> primes = {2, 3, 5, 7, 11, 13, 17, 19, 23, 29};

    bool repeatsPrime(long long product) {
        for (int p : primes) {
            if (product % (p * p) == 0) return true;
        }
        return false;
    }

    int choose(const vector<int>& nums, size_t i, long long product) {
        if (repeatsPrime(product)) return 0;
        if (i == nums.size()) return product > 1 ? 1 : 0;
        int value = nums[i];
        long long total = 0;
        // Taking the value multiplies the product by it. Skipping it multiplies by 1.
        for (int factor : {value, 1}) {
            total += choose(nums, i + 1, product * factor);
        }
        int count = (int)(total % MOD);
        return count;
    }

public:
    int countGoodSubsets(vector<int>& nums) {
        return choose(nums, 0, 1);
    }
};
