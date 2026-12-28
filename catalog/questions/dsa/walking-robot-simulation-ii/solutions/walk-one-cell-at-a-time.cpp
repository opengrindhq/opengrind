#include <string>
#include <vector>
using namespace std;

class Robot {
    // East, North, West, South: counterclockwise order.
    const vector<vector<int>> DIRS = {{1, 0}, {0, 1}, {-1, 0}, {0, -1}};
    const vector<string> NAMES = {"East", "North", "West", "South"};
    int w, h;
    int x = 0, y = 0, d = 0;

public:
    Robot(int width, int height) : w(width), h(height) {}

    void step(int num) {
        for (int i = 0; i < num; i++) {
            int dx = DIRS[d][0], dy = DIRS[d][1];
            int aheadX = x + dx;
            int aheadY = y + dy;
            if (aheadX < 0 || aheadX >= w || aheadY < 0 || aheadY >= h) {
                d = (d + 1) % 4;  // blocked: turn, then take the step the new way
                dx = DIRS[d][0];
                dy = DIRS[d][1];
            }
            x += dx;
            y += dy;
        }
    }

    vector<int> getPos() const {
        return {x, y};
    }

    string getDir() const {
        return NAMES[d];
    }
};
