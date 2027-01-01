#include <string>
using namespace std;

class Solution {
public:
    string binaryFraction(double n) {
        if (n == 0) return "0";
        string bits;
        while (n > 0 && bits.size() < 30) {
            char digit;
            double doubled = n * 2;
            if (doubled >= 1) {
                digit = '1';
                n = doubled - 1;
            } else {
                digit = '0';
                n = doubled;
            }
            bits += digit;
        }
        if (n > 0) return "ERROR";
        return "0." + bits;
    }
};
