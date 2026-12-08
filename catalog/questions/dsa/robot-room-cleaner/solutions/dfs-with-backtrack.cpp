#include <array>
#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    void cleanRoom(Robot& robot) {
        const int steps[4][2] = {{-1, 0}, {0, 1}, {1, 0}, {0, -1}};
        int facing = 0;
        auto face = [&](int d) {
            while (facing != d) {
                robot.turnRight();
                facing = (facing + 1) % 4;
            }
        };
        set<pair<int, int>> seen;
        seen.insert({0, 0});
        robot.clean();
        vector<array<int, 3>> stack;  // row, col, next direction to try
        stack.push_back({0, 0, 0});
        vector<int> entered;  // the direction taken into each cell on the stack, except the first
        while (!stack.empty()) {
            if (stack.back()[2] == 4) {
                stack.pop_back();
                if (!entered.empty()) {
                    int back = (entered.back() + 2) % 4;
                    entered.pop_back();
                    face(back);
                    robot.move();
                }
                continue;
            }
            int d = stack.back()[2]++;
            int r = stack.back()[0] + steps[d][0], c = stack.back()[1] + steps[d][1];
            if (seen.count({r, c})) continue;
            face(d);
            if (robot.move()) {
                seen.insert({r, c});
                robot.clean();
                stack.push_back({r, c, 0});
                entered.push_back(d);
            }
        }
    }
};
