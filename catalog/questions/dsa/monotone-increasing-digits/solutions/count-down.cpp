#include <string>
using namespace std;

class Solution {
public:
    int monotoneIncreasingDigits(int n) {
        int x = n;
        while (true) {
            string digits = to_string(x);
            size_t drop = 1;  // walks to the first digit smaller than the one before it, or past the end
            while (drop < digits.size() && digits[drop - 1] <= digits[drop]) {
                drop++;
            }
            if (drop == digits.size()) {
                return x;
            }
            x--;
        }
    }
};
