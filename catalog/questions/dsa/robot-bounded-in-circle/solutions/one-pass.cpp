#include <string>
using namespace std;

class Solution {
public:
    bool isRobotBounded(string instructions) {
        int x = 0, y = 0;
        int dx = 0, dy = 1;  // facing north
        for (char c : instructions) {
            if (c == 'G') {
                x += dx;
                y += dy;
            } else if (c == 'L') {
                int t = dx;
                dx = -dy;
                dy = t;
            } else {
                int t = dx;
                dx = dy;
                dy = -t;
            }
        }
        bool home = x == 0 && y == 0;
        bool turned = dx != 0 || dy != 1;
        // Either one is enough: the passes that follow bring the robot back to the start.
        return home || turned;
    }
};
