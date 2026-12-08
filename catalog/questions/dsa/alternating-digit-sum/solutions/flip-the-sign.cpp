#include <string>
using namespace std;

class Solution {
public:
    int alternateDigitSum(int n) {
        int total = 0;
        int sign = 1;
        for (char c : to_string(n)) {
            total += sign * (c - '0');
            sign = -sign;
        }
        return total;
    }
};
