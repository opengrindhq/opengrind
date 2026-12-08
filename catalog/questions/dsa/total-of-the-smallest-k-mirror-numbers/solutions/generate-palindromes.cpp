#include <vector>
using namespace std;

class Solution {
public:
    long long pow10i(int e) {
        long long p = 1;
        for (int i = 0; i < e; i++) p *= 10;
        return p;
    }

    long long reverseDigits(long long x) {
        long long r = 0;
        while (x > 0) {
            r = r * 10 + x % 10;
            x /= 10;
        }
        return r;
    }

    bool isPalindromeInBase(long long x, int base) {
        vector<int> digits;
        while (x > 0) {
            digits.push_back(x % base);
            x /= base;
        }
        for (size_t i = 0, j = digits.size() - 1; i < j; i++, j--) {
            if (digits[i] != digits[j]) return false;
        }
        return true;
    }

    long long kMirror(int k, int n) {
        long long total = 0;
        int found = 0;
        for (int length = 1;; length++) {
            // A base 10 palindrome is set by its first half; odd lengths share the middle digit.
            int halfLen = (length + 1) / 2;
            long long low = pow10i(halfLen - 1), high = pow10i(halfLen);
            for (long long half = low; half < high; half++) {
                long long pal = (length % 2) ? half * pow10i(halfLen - 1) + reverseDigits(half / 10)
                                             : half * pow10i(halfLen) + reverseDigits(half);
                if (isPalindromeInBase(pal, k)) {
                    total += pal;
                    if (++found == n) return total;
                }
            }
        }
    }
};
