#include <string>
using namespace std;

class Solution {
public:
    string binaryFraction(double n) {
        if (n == 0) return "0";
        string bits;
        while (n > 0 && bits.size() < 30) {
            n *= 2;
            if (n >= 1) {
                bits += '1';
                n -= 1;
            } else {
                bits += '0';
            }
        }
        if (n > 0) return "ERROR";
        return "0." + bits;
    }
};
