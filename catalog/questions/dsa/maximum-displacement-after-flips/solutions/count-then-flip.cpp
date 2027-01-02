#include <algorithm>
#include <cstdlib>
#include <string>
using namespace std;

class Solution {
public:
    int maxDisplacement(string commands, int flips) {
        int forward = 0;
        for (char c : commands) {
            if (c == 'S') forward++;
        }
        int back = (int)commands.size() - forward;
        int start = forward - back;
        int up = start;
        int down = start;
        for (int flip = 1; flip <= flips; flip++) {
            int upMove = flip <= back ? 2 : -2;
            int downMove = flip <= forward ? -2 : 2;
            up += upMove;
            down += downMove;
        }
        return max(abs(up), abs(down));
    }
};
