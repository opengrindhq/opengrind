#include <vector>
using namespace std;

class Solution {
public:
    int countUnlockingPermutations(vector<int>& complexity) {
        const long long MOD = 1000000007LL;
        for (size_t i = 1; i < complexity.size(); i++) {
            if (complexity[i] <= complexity[0]) return 0;
        }
        long long result = 1;
        for (size_t k = 2; k < complexity.size(); k++) {
            long long after = result;  // orders for the others, once one of the k is unlocked
            result = (long long)k * after % MOD;
        }
        return (int)result;
    }
};
