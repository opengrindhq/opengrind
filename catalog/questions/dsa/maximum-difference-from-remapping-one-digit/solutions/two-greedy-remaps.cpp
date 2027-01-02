#include <string>
using namespace std;

class Solution {
public:
    int minMaxDifference(int num) {
        string digits = to_string(num);
        char leading = digits[0];
        char growing = 0;  // the first digit below nine, once the loop meets it
        string largest, smallest;
        for (char digit : digits) {
            if (growing == 0 && digit != '9') growing = digit;
            largest += digit == growing ? '9' : digit;
            smallest += digit == leading ? '0' : digit;
        }
        return stoi(largest) - stoi(smallest);
    }
};
