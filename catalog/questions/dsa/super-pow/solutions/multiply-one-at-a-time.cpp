#include <vector>
using namespace std;

class Solution {
public:
    int superPow(int a, vector<int>& b) {
        vector<int> exponent = b;  // too long for any integer type, so count down on its digits
        long long result = 1;
        while (takeOne(exponent)) {
            long long product = result * a;
            result = product % 1337;  // keep only what is left after the whole 1337s
        }
        return (int)result;
    }

private:
    // Subtracts one from the number the digits spell. Returns false when it is already zero.
    bool takeOne(vector<int>& digits) {
        int i = (int)digits.size() - 1;
        while (i >= 0 && digits[i] == 0) i--;
        if (i < 0) return false;
        digits[i]--;
        for (int j = i + 1; j < (int)digits.size(); j++) digits[j] = 9;
        return true;
    }
};
