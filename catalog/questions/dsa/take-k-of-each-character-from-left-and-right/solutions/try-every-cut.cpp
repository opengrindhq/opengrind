#include <algorithm>
#include <array>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int takeCharacters(string s, int k) {
        int n = (int)s.size();
        vector<array<int, 3>> prefix(n + 1, {0, 0, 0});
        for (int i = 0; i < n; i++) {
            prefix[i + 1] = prefix[i];
            prefix[i + 1][s[i] - 'a']++;
        }
        int best = n + 1;
        for (int left = 0; left <= n; left++) {
            // The fewest from the right that is enough with this many from the left. n + 1 means none is.
            int needRight = n + 1;
            for (int right = 0; right <= n - left; right++) {
                bool enough = true;
                for (int c = 0; c < 3; c++) {
                    int taken = prefix[left][c] + prefix[n][c] - prefix[n - right][c];
                    if (taken < k) enough = false;
                }
                if (enough) needRight = min(needRight, right);
            }
            int firstRight = n - needRight;
            int minutes = left + n - firstRight;
            best = min(best, minutes);
        }
        return best > n ? -1 : best;
    }
};
