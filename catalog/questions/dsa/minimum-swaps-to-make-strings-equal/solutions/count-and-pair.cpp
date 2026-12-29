#include <string>
using namespace std;

class Solution {
public:
    int minimumSwap(string s1, string s2) {
        int xOverY = 0;
        int yOverX = 0;
        for (size_t i = 0; i < s1.size(); i++) {
            char top = s1[i];
            char bottom = s2[i];
            if (top == 'x' && bottom == 'y') {
                xOverY++;
            } else if (top == 'y' && bottom == 'x') {
                yOverX++;
            }
        }

        int total = xOverY + yOverX;
        if (total % 2 != 0) {
            return -1;
        }
        int pairSwaps = xOverY / 2 + yOverX / 2;
        int leftoverSwaps = 2 * (xOverY % 2);
        return pairSwaps + leftoverSwaps;
    }
};
