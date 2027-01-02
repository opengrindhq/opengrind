#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int maxDiff(string s) {
        int n = (int)s.size();
        int best = -n;  // the lowest score a substring can have
        for (int start = 0; start < n; start++) {
            int score = 0;
            for (int end = start; end < n; end++) {
                int worth = s[end] == '0' ? 1 : -1;
                score += worth;  // the substring from start to end
                best = max(best, score);
            }
        }
        return best;
    }
};
