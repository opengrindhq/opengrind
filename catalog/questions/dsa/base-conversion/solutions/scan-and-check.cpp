#include <string>
using namespace std;

class Solution {
public:
    int toDecimal(string digits, int base) {
        long long value = 0;
        for (char ch : digits) {
            int d = (ch >= 'A') ? ch - 'A' + 10 : ch - '0';
            if (d >= base) return -1;
            value = value * base + d;
        }
        return (int)value;
    }
};
