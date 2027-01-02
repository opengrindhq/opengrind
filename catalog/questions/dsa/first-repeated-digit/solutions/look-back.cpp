#include <string>
using namespace std;

class Solution {
public:
    int firstRepeatedDigit(string& digits) {
        for (int i = 0; i < (int)digits.size(); i++) {
            for (int j = 0; j < i; j++) {
                if (digits[j] == digits[i]) return digits[i] - '0';
            }
        }
        return -1;
    }
};
