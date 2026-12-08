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
                int dy = row - c[1];
                if (dy * dy > c[2] * c[2]) continue;
                int rest = c[2] * c[2] - dy * dy;
                int half = (int)sqrt((double)rest);
                while (half * half > rest) half--;
                while ((half + 1) * (half + 1) <= rest) half++;
                diff[c[0] - half] += 1;
                diff[c[0] + half + 1] -= 1;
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
