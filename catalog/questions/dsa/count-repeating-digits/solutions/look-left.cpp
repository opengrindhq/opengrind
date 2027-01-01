#include <string>
using namespace std;

class Solution {
public:
    int countRepeatingDigits(int n) {
        string digits = to_string(n);
        int repeats = 0;
        for (int i = 0; i < (int)digits.size(); i++) {
            char digit = digits[i];
            for (int j = 0; j < i; j++) {
                if (digits[j] == digit) {
                    repeats++;
                    break;
                }
            }
        }
        return repeats;
    }
};
