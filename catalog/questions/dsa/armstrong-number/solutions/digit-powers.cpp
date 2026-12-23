#include <string>
using namespace std;

class Solution {
public:
    bool isArmstrong(int num) {
        string digits = to_string(num);
        int k = digits.size();  // the exponent, the same for every digit
        long long total = 0;    // nine digits of 9 add up to more than an int holds
        for (char d : digits) {
            int digit = d - '0';
            long long power = 1;
            for (int i = 0; i < k; i++) power *= digit;
            total += power;
        }
        return total == num;
    }
};
