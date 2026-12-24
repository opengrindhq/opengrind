#include <algorithm>
#include <string>
using namespace std;

class Solution {
    // The fewest turns that leave s[i..j] on the strip.
    int solve(const string& s, int i, int j) {
        if (i > j) return 0;
        int rest = solve(s, i + 1, j);
        int alone = 1 + rest;  // print s[i] in its own turn
        int best = alone;
        for (int k = i + 1; k <= j; k++) {
            if (s[k] == s[i]) {
                // The turn that prints s[k] starts early enough to print s[i] too.
                int between = solve(s, i + 1, k - 1);
                int onward = solve(s, k, j);
                int shared = between + onward;
                best = min(best, shared);
            }
        }
        return best;
    }

public:
    int strangePrinter(string s) {
        return solve(s, 0, (int)s.size() - 1);
    }
};
