#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int minimumSum(int num) {
        string digits = to_string(num);
        sort(digits.begin(), digits.end());
        // The two smallest digits take the tens places and the two largest take the units places.
        int tens = (digits[0] - '0') + (digits[1] - '0');
        int units = (digits[2] - '0') + (digits[3] - '0');
        return tens * 10 + units;
    }
};
