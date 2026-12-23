#include <iostream>
using namespace std;

class Solution {
public:
    bool checkPerfectNumber(int num) {
        long long total = 0;
        for (int d = 1; d < num; d++) {
            int remainder = num % d;
            if (remainder == 0) total += d;
        }
        return total == num;
    }
};
