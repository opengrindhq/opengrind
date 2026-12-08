#include <string>
using namespace std;

class Solution {
public:
    int minMovesToMakePalindrome(string s) {
        int moves = 0;
        while (s.size() > 1) {
            char c = s[0];
            int j = (int)s.rfind(c);
            if (j == 0) {
                // The only copy of c is at the front, so it has to go to the centre.
                moves += (int)s.size() / 2;
                s.erase(0, 1);
            } else {
                moves += (int)s.size() - 1 - j;
                s.erase(j, 1);
                s.erase(0, 1);
            }
        }
        return moves;
    }
};
