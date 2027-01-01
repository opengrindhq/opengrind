#include <string>
using namespace std;

class Solution {
public:
    string binaryFraction(double n) {
        if (n == 0) return "0";
        string bits;
        double place = 0.5;  // what the first digit after the point is worth
        while (n > 0 && bits.size() < 30) {
            char digit;
            if (n >= place) {
                digit = '1';
                n -= place;
            } else {
                digit = '0';
            }
            bits += digit;
            place /= 2;
        }
        if (n > 0) return "ERROR";
        return "0." + bits;
    }
};
