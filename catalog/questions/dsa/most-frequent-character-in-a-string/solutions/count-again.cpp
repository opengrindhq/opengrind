#include <string>
using namespace std;

class Solution {
public:
    char mostFrequentChar(string s) {
        int n = (int)s.size();
        char best = s[0];
        int bestCount = 0;
        for (int i = 0; i < n; i++) {
            char letter = s[i];
            int count = 0;
            for (int j = 0; j < n; j++) {
                if (s[j] == letter) count++;
            }
            if (count > bestCount) { // a tie keeps the earlier character
                best = letter;
                bestCount = count;
            }
        }
        return best;
    }
};
