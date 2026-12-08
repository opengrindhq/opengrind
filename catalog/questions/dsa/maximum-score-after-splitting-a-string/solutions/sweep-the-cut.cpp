#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int maxScore(string s) {
        int onesRight = count(s.begin(), s.end(), '1');
        int zerosLeft = 0, best = 0;
        for (size_t k = 0; k + 1 < s.size(); k++) {
            if (s[k] == '0') zerosLeft++;
            else onesRight--;
            best = max(best, zerosLeft + onesRight);
        }
        return best;
    }
};
