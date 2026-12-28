#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    bool canReachCorner(int xCorner, int yCorner, vector<vector<int>>& circles) {
        long long X = xCorner, Y = yCorner;
        int m = circles.size();
        int topLeft = m, bottomRight = m + 1;
        vector<int> parent(m + 2);
        for (int i = 0; i < m + 2; i++) parent[i] = i;
        auto root = [&](int v) {
            while (parent[v] != v) {
                parent[v] = parent[parent[v]];
                v = parent[v];
            }
            return v;
        };
        auto join = [&](int a, int b) { parent[root(a)] = root(b); };
        for (int i = 0; i < m; i++) {
            long long x = circles[i][0], y = circles[i][1], r = circles[i][2];
            long long cx = min(x, X), cy = min(y, Y);
            long long r2 = r * r;
            long long dTL = min(x * x + (y - cy) * (y - cy), (y - Y) * (y - Y) + (x - cx) * (x - cx));
            if (dTL <= r2) join(i, topLeft);
            long long dBR = min(y * y + (x - cx) * (x - cx), (x - X) * (x - X) + (y - cy) * (y - cy));
            if (dBR <= r2) join(i, bottomRight);
        }
        for (int i = 0; i < m; i++) {
            for (int j = i + 1; j < m; j++) {
                long long dx = (long long)circles[i][0] - circles[j][0];
                long long dy = (long long)circles[i][1] - circles[j][1];
                long long sr = (long long)circles[i][2] + circles[j][2];
                long long apart = dx * dx + dy * dy, reach = sr * sr;
                if (apart <= reach) {
                    // (mx / sr, my / sr) is a point in both circles; an overlap outside the rectangle blocks nothing
                    long long mx = (long long)circles[i][0] * circles[j][2] + (long long)circles[j][0] * circles[i][2];
                    long long my = (long long)circles[i][1] * circles[j][2] + (long long)circles[j][1] * circles[i][2];
                    if (mx < sr * X && my < sr * Y) join(i, j);
                }
            }
        }
        return root(topLeft) != root(bottomRight);
    }
};
