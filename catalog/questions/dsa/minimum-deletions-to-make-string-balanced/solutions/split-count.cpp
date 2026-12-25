#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int minimumDeletions(string s) {
        int n = (int)s.size();
        int best = n;
        for (int split = 0; split <= n; split++) {
            // Before the split only a's may stay, and from the split on only b's may stay.
            int bLeft = 0;
            int aRight = 0;
            for (int i = 0; i < n; i++) {
                if (i < split && s[i] == 'b') {
                    bLeft++;
                }
                if (i >= split && s[i] == 'a') {
                    aRight++;
                }
            }
            int cost = bLeft + aRight;
            best = min(best, cost);
        }
        return best;
    }
};
