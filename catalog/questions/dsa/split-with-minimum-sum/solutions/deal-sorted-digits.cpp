#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int splitNum(int num) {
        string digits = to_string(num);
        sort(digits.begin(), digits.end());
        string first, second;
        for (size_t i = 0; i < digits.size(); i++) {
            // Deal the sorted digits out in turn.
            if (i % 2 == 0) {
                first += digits[i];
            } else {
                second += digits[i];
            }
        }
        return stoi(first) + stoi(second);
    }
};
