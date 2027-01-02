#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int countBalancedPermutations(string num) {
        const int MOD = 1000000007;
        string digits = num;
        sort(digits.begin(), digits.end());
        int found = 0;
        do {
            int evenSum = 0, oddSum = 0;
            for (size_t i = 0; i < digits.size(); i++) {
                if (i % 2 == 0) evenSum += digits[i] - '0';
                else oddSum += digits[i] - '0';
            }
            if (evenSum == oddSum) found = (found + 1) % MOD;
        } while (next_permutation(digits.begin(), digits.end()));  // skips repeats
        return found;
    }
};
