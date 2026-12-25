#include <string>
using namespace std;

class Solution {
public:
    int toDecimal(string digits, int base) {
        long long total = 0;
        for (char ch : digits) {
            int value = (ch >= 'A') ? ch - 'A' + 10 : ch - '0';
            if (value >= base) return -1;
            long long shifted = total * base;
            total = shifted + value;
        }
        return (int)total;
    }
};
