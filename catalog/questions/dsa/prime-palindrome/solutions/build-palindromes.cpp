#include <cmath>
using namespace std;

class Solution {
public:
    int primePalindrome(int n) {
        // A palindrome with an even number of digits is a multiple of 11, so 11 is the only prime one.
        for (int prime : {2, 3, 5, 7, 11}) {
            if (prime >= n) {
                return prime;
            }
        }
        int digits = to_string(n).size();
        if (digits % 2 == 0) {
            digits++;
        }
        while (true) {
            int size = (digits + 1) / 2;
            int low = 1;
            for (int i = 1; i < size; i++) {
                low *= 10;
            }
            for (int half = low; half < low * 10; half++) {
                string text = to_string(half);
                string mirror = text.substr(0, text.size() - 1);
                reverse(mirror.begin(), mirror.end());
                long long candidate = stoll(text + mirror);
                if (candidate >= n && isPrime(candidate)) {
                    return (int)candidate;
                }
            }
            digits += 2;
        }
    }

private:
    bool isPrime(long long x) {
        if (x < 2 || x % 2 == 0) {
            return x == 2;
        }
        for (long long d = 3; d * d <= x; d += 2) {
            if (x % d == 0) {
                return false;
            }
        }
        return true;
    }
};
