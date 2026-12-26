#include <set>
#include <utility>
using namespace std;

class Solution {
public:
    bool isReachableAtTime(int sx, int sy, int fx, int fy, int t) {
        set<pair<int, int>> cells = {{sx, sy}};
        for (int second = 0; second < t; second++) {
            set<pair<int, int>> next;
            for (const auto& [x, y] : cells) {
                for (int stepX = -1; stepX <= 1; stepX++) {
                    for (int stepY = -1; stepY <= 1; stepY++) {
                        if (stepX != 0 || stepY != 0) next.insert({x + stepX, y + stepY});
                    }
                }
            }
            cells = move(next);
        }
        return cells.count({fx, fy}) > 0;
    }
};
