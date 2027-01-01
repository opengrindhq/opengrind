#include <cmath>
using namespace std;

class Solution {
public:
    long long countLuckyNumbers(long long l, long long r) {
        long long high = upTo(r);
        long long low = upTo(l - 1);
        long long answer = high - low;
        return answer;
    }

private:
    static long long upTo(long long n) {
        if (n <= 0) return 0;
        long long root = (long long)sqrtl((long double)n);
        while (root * root > n) root--;
        while ((root + 1) * (root + 1) <= n) root++;
        long long full = 3 * (root - 1);  // every smaller root has all three of its lucky numbers
        long long total = full;
        for (int k = 0; k < 3; k++) {
            long long x = root * root + k * root;
            long long counted = x <= n ? 1 : 0;
            total += counted;
        }
        return total;
    }
};
