#include <string>
using namespace std;

class Solution {
public:
    long long makeIntegerBeautiful(long long n, int target) {
        long long x = 0;
        while (true) {
            long long m = n + x;
            string digits = to_string(m);
            int digitSum = 0;
            for (char d : digits) digitSum += d - '0';
            if (digitSum <= target) return x;
            x++;
        }
    }
};
