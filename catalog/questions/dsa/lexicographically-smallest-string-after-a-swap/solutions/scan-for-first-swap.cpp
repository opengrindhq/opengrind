#include <string>
using namespace std;

class Solution {
public:
    string getSmallestString(string s) {
        string digits = s;
        for (size_t i = 0; i + 1 < digits.size(); i++) {
            char left = digits[i], right = digits[i + 1];
            bool sameParity = (left - right) % 2 == 0;
            if (left > right && sameParity) {
                digits[i] = right;
                digits[i + 1] = left;
                break;
            }
        }
        return digits;
    }
};
