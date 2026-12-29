#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int minDeletions(string s) {
        int n = s.size();
        int count[10] = {0};
        for (char c : s) count[c - '0']++;
        string digits;
        int best = 0; // one digit, repeated
        for (int d = 0; d < 10; d++) {
            if (count[d] > 0) digits += char('0' + d);
            best = max(best, count[d]);
        }
        for (size_t a = 0; a < digits.size(); a++) {
            for (size_t b = a + 1; b < digits.size(); b++) {
                char x = digits[a];
                char y = digits[b];
                int turns = 0;
                char last = 0;
                for (char c : s) {
                    if (c != x && c != y) continue;
                    if (c != last) { // the other digit: it takes its turn
                        turns++;
                        last = c;
                    }
                }
                int even = turns - turns % 2; // an odd length fails, so drop one
                best = max(best, even);
            }
        }
        int fewest = n - best;
        return fewest;
    }
};
