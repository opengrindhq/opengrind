#include <iostream>
using namespace std;

class Solution {
public:
    bool checkPerfectNumber(int num) {
        if (num < 2) return false;
        long long total = 1;
        for (long long d = 2; d * d <= num; d++) {
            long long remainder = num % d;
            long long other = num / d;
            if (remainder == 0) {
                total += d;
                if (other != d) total += other;
            }
        }
        return total == num;
    }
};
