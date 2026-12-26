#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int maxScore(string s) {
        int n = (int)s.size();
        int totalOnes = (int)count(s.begin(), s.end(), '1');
        int zerosLeft = 0;
        int onesRight = totalOnes;  // before the first cut, every character is on the right
        int best = 0;
        for (int cut = 1; cut < n; cut++) {  // stops while the right part still holds a character
            char c = s[cut - 1];  // the character the cut passes: it moves from the right part to the left
            if (c == '0') zerosLeft++;
            else onesRight--;
            int score = zerosLeft + onesRight;
            best = max(best, score);
        }
        return best;
    }
};
