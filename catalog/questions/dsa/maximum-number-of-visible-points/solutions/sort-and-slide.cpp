#include <vector>
#include <algorithm>
#include <cmath>
using namespace std;

class Solution {
public:
    int visiblePoints(vector<vector<int>>& points, int angle, vector<int>& location) {
        const double eps = 1e-9;
        const double pi = acos(-1.0);
        int atSpot = 0;
        vector<double> dirs;
        for (auto& p : points) {
            int dx = p[0] - location[0], dy = p[1] - location[1];
            if (dx == 0 && dy == 0) {
                atSpot++;  // always seen, whichever way the watcher faces
                continue;
            }
            double d = atan2((double)dy, (double)dx) * 180.0 / pi;
            if (d < 0) d += 360.0;
            dirs.push_back(d);
        }
        sort(dirs.begin(), dirs.end());
        int n = dirs.size();
        // Each direction again a full turn later, so a wedge can pass east.
        vector<double> doubled(dirs);
        for (double d : dirs) doubled.push_back(d + 360.0);
        int best = 0, j = 0;
        for (int i = 0; i < n; i++) {
            double start = doubled[i];
            double edge = start + angle;
            while (j < i + n && doubled[j] <= edge + eps) j++;
            int seen = j - i;
            best = max(best, seen);
        }
        return best + atSpot;
    }
};
