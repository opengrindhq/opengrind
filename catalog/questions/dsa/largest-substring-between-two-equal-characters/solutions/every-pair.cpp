#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int maxLengthBetweenEqualCharacters(string s) {
        int best = -1;
        for (int i = 0; i < (int)s.size(); i++) {
            for (int j = i + 1; j < (int)s.size(); j++) {
                if (s[i] == s[j]) {
                    int gap = j - i - 1;
                    best = max(best, gap);
                }
            }
        }
        return best;
    }
};
