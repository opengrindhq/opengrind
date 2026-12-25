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
        int n = dirs.size();
        vector<double> gaps(n);
        int best = 0;
        // Some best wedge starts at one of the directions, so try each direction as its start.
        for (double start : dirs) {
            // How far counterclockwise each direction is from the start.
            for (int k = 0; k < n; k++) gaps[k] = fmod(dirs[k] - start + 360.0, 360.0);
            int seen = 0;
            for (double gap : gaps) {
                if (gap <= angle + eps || gap >= 360.0 - eps) seen++;
            }
            best = max(best, seen);
        }
        return best + atSpot;
    }
};
