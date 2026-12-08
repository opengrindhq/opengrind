#include <string>
using namespace std;

class Solution {
public:
    bool isBalanced(string num) {
        int difference = 0;
        for (size_t i = 0; i < num.size(); i++) {
            int digit = num[i] - '0';
            difference += (i % 2 == 0) ? digit : -digit;
        }
        return difference == 0;
    }
};
