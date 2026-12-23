#include <algorithm>
#include <cstdlib>
#include <unordered_map>
#include <vector>
using namespace std;

static int gcdOf(int a, int b) {
    while (b != 0) {
        int t = a % b;
        a = b;
        b = t;
    }
    return a;
}

class Solution {
public:
    int maxPoints(vector<vector<int>>& points) {
        int n = points.size();
        int best = min(n, 2);
        for (int i = 0; i < n; i++) {
            int x1 = points[i][0], y1 = points[i][1];
            unordered_map<long long, int> steps;
            for (int j = 0; j < n; j++) {
                if (j == i) continue;
                int x2 = points[j][0], y2 = points[j][1];
                int dx = x2 - x1;
                int dy = y2 - y1;
                // A line runs both ways: turn the step to point right, or straight up.
                if (dx < 0 || (dx == 0 && dy < 0)) {
                    dx = -dx;
                    dy = -dy;
                }
                int g = gcdOf(abs(dx), abs(dy));
                // Dividing by the common factor gives every point on one line the same key.
                long long key = (long long)(dx / g) * 100000LL + (dy / g);
                steps[key]++;
            }
            int most = 0;
            for (auto& entry : steps) most = max(most, entry.second);
            int through = most + 1;  // the anchor is on the line too
            best = max(best, through);
        }
        return best;
    }
};
