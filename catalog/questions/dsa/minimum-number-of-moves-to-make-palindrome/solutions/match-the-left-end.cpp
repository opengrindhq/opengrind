#include <string>
using namespace std;

class Solution {
public:
    int minMovesToMakePalindrome(string s) {
        int moves = 0;
        while (s.size() > 1) {
            char c = s[0];
            int j = (int)s.rfind(c);
            int swaps;
            if (j == 0) {
                // The only copy of c is at the front, so it has to go to the centre.
                swaps = (int)s.size() / 2;
                s.erase(0, 1);
            } else {
                swaps = (int)s.size() - 1 - j;
                s.erase(j, 1);
                s.erase(0, 1);
            }
            moves += swaps;
        }
        return moves;
    }
};
