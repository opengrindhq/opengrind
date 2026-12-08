#include <algorithm>
#include <cmath>
#include <string>
using namespace std;

class Solution {
public:
    int largestPalindrome(int n) {
        if (n == 1) return 9;  // one-digit factors give products up to 81, and 9 is the largest palindrome among them
        long long hi = 1;
        for (int i = 0; i < n; i++) hi *= 10;
        hi -= 1;
        long long lo = hi / 10 + 1;
        for (long long half = hi; half >= lo; half--) {
            string s = to_string(half);
            string t = s;
            reverse(t.begin(), t.end());
            long long p = stoll(s + t);
            // One less than the square root, so rounding can never skip a factor.
            long long low = max((long long)sqrtl((long double)p) - 1, (p + hi - 1) / hi);
            for (long long d = hi; d >= low; d--) {
                if (p % d == 0) return (int)(p % 1337);
            }
        }
        return -1;
    }
};
