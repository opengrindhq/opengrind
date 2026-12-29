#include <string>
using namespace std;

class Solution {
public:
    string nthNumber(int n) {
        long long cur = 0;
        for (int found = 1; found <= n; found++) {
            // Go up one at a time to the next number whose digits add up to 10.
            cur++;
            while (digitSum(cur) != 10) cur++;
        }
        return to_string(cur);
    }

private:
    int digitSum(long long x) {
        int total = 0;
        while (x > 0) {
            total += x % 10;
            x /= 10;
        }
        return total;
    }
};
