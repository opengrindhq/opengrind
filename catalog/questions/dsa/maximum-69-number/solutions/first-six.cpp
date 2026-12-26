#include <string>
using namespace std;

class Solution {
public:
    int maximum69Number(int num) {
        string digits = to_string(num);
        for (size_t i = 0; i < digits.size(); i++) {
            if (digits[i] == '6') {
                digits[i] = '9';
                break;
            }
        }
        return stoi(digits);
    }
};
