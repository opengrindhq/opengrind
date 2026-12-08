#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int maxTwoDigit(string s) {
        int best = 0;
        for (size_t i = 0; i + 1 < s.size(); i++) {
            best = max(best, (s[i] - '0') * 10 + (s[i + 1] - '0'));
        }
        return best;
    }
};
