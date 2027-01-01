#include <algorithm>
#include <cmath>
#include <vector>
using namespace std;

class Solution {
public:
    int countLatticePoints(vector<vector<int>>& circles) {
        int top = 1;
        for (auto& c : circles) top = max(top, max(c[0], c[1]) + c[2] + 1);
        int total = 0;
        for (int row = 0; row < top; row++) {
            vector<int> diff(top + 1, 0);
            for (auto& c : circles) {
                int x = c[0], y = c[1], r = c[2];
                int dy = row - y;
                int rest = r * r - dy * dy;
                if (rest < 0) continue;  // the circle doesn't reach this row
                int half = (int)sqrt((double)rest);
                while (half * half > rest) half--;
                while ((half + 1) * (half + 1) <= rest) half++;
                int start = x - half;
                int past = x + half + 1;
                diff[start] += 1;
                diff[past] -= 1;
            }
            int covered = 0;
            for (int col = 0; col < top; col++) {
                covered += diff[col];
                if (covered > 0) total++;
            }
        }
        return total;
    }
};
