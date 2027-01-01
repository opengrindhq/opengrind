#include <string>
using namespace std;

class Solution {
public:
    bool isBalanced(string num) {
        int difference = 0; // even total minus odd total, so far
        for (int position = 0; position < (int)num.size(); position++) {
            int digit = num[position] - '0';
            int change = position % 2 == 0 ? digit : -digit;
            difference += change;
        }
        return difference == 0;
    }
};
