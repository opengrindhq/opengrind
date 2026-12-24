#include <cstdlib>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int minAreaRect(vector<vector<int>>& points) {
        // Each point becomes one number, so the set can hash it.
        auto key = [](long long x, long long y) { return x * 100001 + y; };
        unordered_set<long long> present;
        for (const auto& p : points) {
            present.insert(key(p[0], p[1]));
        }
        long long best = -1;
        int n = points.size();
        for (int i = 0; i < n - 1; i++) {
            int x1 = points[i][0], y1 = points[i][1];
            for (int j = i + 1; j < n; j++) {
                int x2 = points[j][0], y2 = points[j][1];
                int width = abs(x1 - x2), height = abs(y1 - y2);
                long long area = (long long)width * height;
                // Points that share an x or a y span no area, so they can't be opposite corners.
                bool rectangle = area > 0 && present.count(key(x1, y2)) && present.count(key(x2, y1));
                if (rectangle && (best < 0 || area < best)) best = area;
            }
        }
        return best < 0 ? 0 : (int)best;
    }
};
