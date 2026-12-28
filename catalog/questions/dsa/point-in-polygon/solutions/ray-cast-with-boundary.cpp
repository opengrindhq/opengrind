#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int pointInPolygon(vector<int>& xs, vector<int>& ys, int px, int py) {
        int n = xs.size();
        bool inside = false;
        for (int i = 0; i < n; i++) {
            int j = (i + 1) % n;
            int x1 = xs[i], y1 = ys[i], x2 = xs[j], y2 = ys[j];
            int cross = (x2 - x1) * (py - y1) - (y2 - y1) * (px - x1);
            bool touching = cross == 0 && min(x1, x2) <= px && px <= max(x1, x2) && min(y1, y2) <= py && py <= max(y1, y2);
            if (touching) {
                return 1;
            }
            bool spans = (y1 > py) != (y2 > py);
            if (spans) {
                long long lhs = (long long)(px - x1) * (y2 - y1);
                long long rhs = (long long)(py - y1) * (x2 - x1);
                bool hit = (y2 > y1) ? lhs < rhs : lhs > rhs;
                if (hit) inside = !inside;
            }
        }
        return inside ? 1 : 0;
    }
};
