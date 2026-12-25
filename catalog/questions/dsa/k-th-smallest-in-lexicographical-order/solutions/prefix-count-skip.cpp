#include <algorithm>
using namespace std;

class Solution {
public:
    int findKthNumber(int n, int k) {
        long long cur = 1;
        long long moves = k - 1;  // the number 1 is already the first in order
        while (moves > 0) {
            // Count the numbers from 1 to n that start with cur, one capped range per digit length.
            long long steps = 0, low = cur, high = cur;
            while (low <= n) {
                long long last = min(high, (long long)n);
                long long size = last - low + 1;
                steps += size;
                low *= 10;
                high = high * 10 + 9;
            }
            if (steps <= moves) {
                cur++;  // skip the whole block of numbers that start with cur
                moves -= steps;
            } else {
                cur *= 10;  // the answer starts with cur, so go one digit deeper
                moves--;
            }
        }
        return (int)cur;
    }
};
