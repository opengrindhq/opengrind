#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int largestFreeRectangle(vector<vector<int>>& points) {
        vector<vector<bool>> occupied(101, vector<bool>(101, false));
        for (auto& p : points) occupied[p[0]][p[1]] = true;
        int best = -1;
        for (auto& a : points) {
            for (auto& b : points) {
                int x1 = a[0], y1 = a[1], x2 = b[0], y2 = b[1];
                if (x1 >= x2 || y1 >= y2) continue;
                if (!occupied[x1][y2] || !occupied[x2][y1]) continue;
                bool blocked = false;
                for (auto& p : points) {
                    int x = p[0], y = p[1];
                    bool corner = (x == x1 || x == x2) && (y == y1 || y == y2);
                    if (x1 <= x && x <= x2 && y1 <= y && y <= y2 && !corner) {
                        blocked = true;
                        break;
                    }
                }
                if (!blocked) best = max(best, (x2 - x1) * (y2 - y1));
            }
        }
        return best;
    }
};
