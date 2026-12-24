#include <string>
using namespace std;

class Solution {
public:
    int findNthDigit(int n) {
        long long position = 0;  // digits written so far
        int number = 0;
        while (true) {
            number++;
            string text = to_string(number);
            long long end = position + (long long)text.size();  // the position of this number's last digit
            if (end >= n) {
                return text[n - position - 1] - '0';
            }
            position = end;
        }
    }
};
