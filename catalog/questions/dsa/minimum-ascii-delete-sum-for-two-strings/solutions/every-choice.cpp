#include <string>
using namespace std;

class Solution {
    // Walk big once, matching the letters of small in order.
    bool inOrder(const string& small, const string& big) {
        size_t at = 0;
        for (char letter : big) {
            if (at < small.size() && small[at] == letter) {
                at++;
            }
        }
        return at == small.size();
    }

public:
    int minimumDeleteSum(string s1, string s2) {
        int m = (int)s1.size();
        int total = 0;
        for (char c : s1) total += c;
        for (char c : s2) total += c;
        int best = total;
        // Each bit of mask says whether that letter of s1 is kept.
        for (long long mask = 0; mask < (1LL << m); mask++) {
            string kept;
            int worth = 0;
            for (int i = 0; i < m; i++) {
                if (mask >> i & 1) {
                    kept += s1[i];
                    worth += s1[i];
                }
            }
            // A kept letter is saved in both strings, so its value comes off the total twice.
            int cost = total - 2 * worth;
            bool fits = inOrder(kept, s2);
            if (fits && cost < best) {
                best = cost;
            }
        }
        return best;
    }
};
