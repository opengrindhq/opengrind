#include <vector>
using namespace std;

class Solution {
    static constexpr long long MOD = 1000000007LL;
    const vector<int> PRIMES = {2, 3, 5, 7, 11, 13, 17, 19, 23, 29};

    // A prime that is in the product twice, or 0 when there is none.
    int repeatedPrime(long long product) {
        for (int p : PRIMES) {
            if (product % (p * p) == 0) {
                return p;
            }
        }
        return 0;
    }

    // Counts this subset and every square-free one made by adding later positions to it.
    long long extend(const vector<int>& nums, int start, long long product) {
        long long total = 1;
        for (int i = start; i < (int)nums.size(); i++) {
            int value = nums[i];
            long long grown = product * value;
            int repeated = repeatedPrime(grown);
            bool squareFree = repeated == 0;
            if (squareFree) {
                total += extend(nums, i + 1, grown);
            }
        }
        return total % MOD;
    }

public:
    int squareFreeSubsets(vector<int>& nums) {
        return (int)((extend(nums, 0, 1) - 1 + MOD) % MOD);
    }
};
