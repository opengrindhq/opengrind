#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int maxDifferingPositions(string s) {
        int n = (int)s.size();
        string t = s;
        sort(t.begin(), t.end());
        int best = 0;
        do {
            int changed = 0;
            for (int k = 0; k < n; k++) {
                if (t[k] != s[k]) {
                    changed++;
                }
            }
            best = max(best, changed);
        } while (next_permutation(t.begin(), t.end()));
        return best;
    }
};
