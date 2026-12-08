#include <string>
using namespace std;

class Solution {
public:
    int findNthDigit(int n) {
        // Numbers with d digits: 9 * 10^(d - 1) of them, and each adds d digits to the stream.
        long long m = n, digits = 1, count = 9, start = 1;
        while (m > digits * count) {
            m -= digits * count;
            digits++;
            count *= 10;
            start *= 10;
        }
        long long number = start + (m - 1) / digits;
        string text = to_string(number);
        return text[(m - 1) % digits] - '0';
    }
};
