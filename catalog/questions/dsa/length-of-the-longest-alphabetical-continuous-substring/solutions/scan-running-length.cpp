#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int longestContinuousSubstring(string s) {
        int best = 0;
        int run = 0;
        for (size_t i = 0; i < s.size(); i++) {
            if (i > 0 && s[i] - s[i - 1] == 1) {
                run++;
            } else {
                run = 1;
            }
            best = max(best, run);
        }
        return best;
    }
};
