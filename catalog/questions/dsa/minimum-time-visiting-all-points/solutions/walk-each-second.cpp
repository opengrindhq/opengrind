#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int minTimeToVisitAllPoints(vector<vector<int>>& points) {
        int total = 0;
        int x = points[0][0], y = points[0][1];
        for (size_t i = 1; i < points.size(); i++) {
            int goalX = points[i][0], goalY = points[i][1];
            int dx = abs(goalX - x);
            int dy = abs(goalY - y);
            while (dx > 0 || dy > 0) {
                if (dx > 0) {
                    x += goalX > x ? 1 : -1;
                    dx--;
                }
                if (dy > 0) {
                    y += goalY > y ? 1 : -1;
                    dy--;
                }
                total++;
            }
        }
        return total;
    }
};
