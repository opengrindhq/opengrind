#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string smallestBinaryMultiple(int n) {
        long long count = 0;
        while (true) {
            count++;
            string number;
            for (long long left = count; left > 0; left /= 2) {
                number += (char)('0' + left % 2);
            }
            reverse(number.begin(), number.end());
            // Divide digit by digit: the number can be too long for an integer.
            int rest = 0;
            for (char digit : number) {
                rest = (10 * rest + (digit - '0')) % n;
            }
            if (rest == 0) {
                return number;
            }
        }
    }
};
