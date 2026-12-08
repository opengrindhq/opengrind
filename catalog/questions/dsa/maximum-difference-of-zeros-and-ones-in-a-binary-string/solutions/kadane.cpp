#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int maxDiff(string s) {
        int cur = s[0] == '0' ? 1 : -1;
        int best = cur;
        for (size_t i = 1; i < s.size(); i++) {
            int step = s[i] == '0' ? 1 : -1;
            cur = max(step, cur + step);
            best = max(best, cur);
        }
        return best;
    }
};
