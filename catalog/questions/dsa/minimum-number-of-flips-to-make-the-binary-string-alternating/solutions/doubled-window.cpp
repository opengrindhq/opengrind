#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int minFlips(string s) {
        int n = s.size();
        // Positions use the parity of the index in the doubled string, so the window is compared
        // with both alternating strings at once: the count and n minus the count.
        int count = 0;
        int best = n;
        for (int k = 0; k < 2 * n; k++) {
            if (s[k % n] != '0' + k % 2) count++;
            if (k >= n && s[k - n] != '0' + (k - n) % 2) count--;
            if (k >= n - 1) best = min(best, min(count, n - count));
        }
        return best;
    }
};
