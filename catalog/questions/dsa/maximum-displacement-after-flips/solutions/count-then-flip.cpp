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
        int up = start - 2 * flips + 4 * min(flips, back);
        int down = start + 2 * flips - 4 * min(flips, forward);
        return max(abs(up), abs(down));
    }
};
