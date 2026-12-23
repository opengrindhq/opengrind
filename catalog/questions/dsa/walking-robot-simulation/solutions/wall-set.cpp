#include <set>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int robotSim(vector<int>& commands, vector<vector<int>>& obstacles) {
        set<pair<long long, long long>> walls;
        for (auto& w : obstacles) walls.insert({w[0], w[1]});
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
                    if (walls.count({nx, ny})) break;
                    x = nx;
                    y = ny;
                    long long dist = x * x + y * y;
                    best = max(best, dist);
                }
            }
        }
        return (int)best;
    }
};
