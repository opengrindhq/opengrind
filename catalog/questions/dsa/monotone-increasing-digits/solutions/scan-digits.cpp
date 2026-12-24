#include <string>
using namespace std;

class Solution {
public:
    int monotoneIncreasingDigits(int n) {
        string digits = to_string(n);
        size_t i = 1;
        while (i < digits.size() && digits[i - 1] <= digits[i]) {
            i++;
        }
        if (i < digits.size()) {
            // Lower the digit before the first drop, stepping back over earlier digits that now drop too.
            while (i > 0 && digits[i - 1] > digits[i]) {
                digits[i - 1]--;
                i--;
            }
            for (size_t j = i + 1; j < digits.size(); j++) {
                digits[j] = '9';
            }
        }
        int answer = stoi(digits);
        return answer;
    }
};
