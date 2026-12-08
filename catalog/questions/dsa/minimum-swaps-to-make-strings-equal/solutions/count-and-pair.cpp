#include <string>
using namespace std;

class Solution {
public:
    int minimumSwap(string s1, string s2) {
        int xOverY = 0;
        int yOverX = 0;
        for (size_t i = 0; i < s1.size(); i++) {
            if (s1[i] == 'x' && s2[i] == 'y') {
                xOverY++;
            } else if (s1[i] == 'y' && s2[i] == 'x') {
                yOverX++;
            }
        }
        if ((xOverY + yOverX) % 2 != 0) {
            return -1;
        }
        return xOverY / 2 + yOverX / 2 + 2 * (xOverY % 2);
    }
};
