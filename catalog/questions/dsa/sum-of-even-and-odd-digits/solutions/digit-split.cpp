#include <vector>
using namespace std;

class Solution {
public:
    vector<int> evenOddDigitSums(int n) {
        int evenSum = 0, oddSum = 0;
        do {
            int digit = n % 10;
            if (digit % 2 == 0) evenSum += digit; else oddSum += digit;
            n /= 10;
        } while (n > 0);
        return {evenSum, oddSum};
    }
};
