#include <iostream>
using namespace std;

class Solution {
public:
    bool checkPerfectNumber(int num) {
        if (num < 2) return false;
        long long total = 1;
        for (long long d = 2; d * d <= num; d++) {
            if (num % d == 0) {
                total += d;
                long long other = num / d;
                if (other != d) total += other;
            }
        }
        return total == num;
    }
};
