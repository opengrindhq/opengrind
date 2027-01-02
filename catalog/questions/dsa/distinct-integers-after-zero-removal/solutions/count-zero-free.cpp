#include <string>
using namespace std;

class Solution {
public:
    long long distinctAfterZeroRemoval(long long n) {
        string digits = to_string(n);
        int places = digits.size();
        // Numbers shorter than n are all below it, so each place can hold any of 1 to 9.
        long long shorter = 0;
        for (int length = 1; length < places; length++) shorter += power9(length);
        long long total = shorter;
        for (int i = 0; i < places; i++) {
            // Every place before this one matches n.
            int digit = digits[i] - '0';
            // No zero-free number can match n here, and any digit from 1 up is too big.
            if (digit == 0) return total;
            int smaller = digit - 1;
            long long free = power9(places - i - 1);
            long long added = smaller * free;
            total += added;
        }
        // n has no zero, so n itself counts.
        total += 1;
        return total;
    }

private:
    long long power9(int exponent) {
        long long power = 1;
        for (int j = 0; j < exponent; j++) power *= 9;
        return power;
    }
};
