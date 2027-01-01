#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countLatticePoints(vector<vector<int>>& circles) {
        int top = 1;
        for (auto& c : circles) top = max(top, max(c[0], c[1]) + c[2] + 1);
        int total = 0;
        for (int px = 0; px < top; px++) {
            for (int py = 0; py < top; py++) {
                for (auto& c : circles) {
                    int x = c[0], y = c[1], r = c[2];
                    int dist = (px - x) * (px - x) + (py - y) * (py - y);
                    int limit = r * r;
                    if (dist <= limit) {
                        total++;
                        break;  // one circle is enough: the point counts once
                    }
                }
            }
        }
        return total;
    }
};
