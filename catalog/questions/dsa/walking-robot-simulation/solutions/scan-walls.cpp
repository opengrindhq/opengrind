#include <vector>
using namespace std;

class Solution {
public:
    int robotSim(vector<int>& commands, vector<vector<int>>& obstacles) {
        long long dx = 0, dy = 1;  // facing north
        long long x = 0, y = 0, best = 0;
        for (int cmd : commands) {
            if (cmd == -2) {  // turn left
                long long t = dx;
                dx = -dy;
                dy = t;
            } else if (cmd == -1) {  // turn right
                long long t = dx;
                dx = dy;
                dy = -t;
            } else {
                for (int step = 0; step < cmd; step++) {
                    long long nx = x + dx, ny = y + dy;
                    if (isWall(obstacles, nx, ny)) break;
                    x = nx;
                    y = ny;
                    long long dist = x * x + y * y;
                    best = max(best, dist);
                }
            }
        }
        return (int)best;
    }

private:
    // Looks at the walls one by one until one matches.
    bool isWall(const vector<vector<int>>& obstacles, long long nx, long long ny) {
        for (auto& w : obstacles) {
            if (w[0] == nx && w[1] == ny) return true;
        }
        return false;
    }
};
