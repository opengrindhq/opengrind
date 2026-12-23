#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int minFlips(string s) {
        int n = s.size();
        // The pattern has 0 at even positions of the doubled string. count is how many characters
        // in the window differ from it; the opposite pattern differs at all the others.
        int count = 0;
        int best = n;
        for (int k = 0; k < 2 * n; k++) {
            int start = max(0, k - n + 1);
            char entering = s[k % n];
            char wanted = '0' + k % 2;
            if (entering != wanted) count++;
            if (k >= n) {
                char leaving = s[start - 1];
                char leavingWanted = '0' + (start - 1) % 2;
                if (leaving != leavingWanted) count--;
            }
            if (k >= n - 1) {
                int other = n - count;
                best = min(best, min(count, other));
            }
        }
        return best;
    }
};
