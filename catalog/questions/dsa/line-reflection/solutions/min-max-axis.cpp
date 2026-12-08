#include <algorithm>
#include <set>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    bool hasReflectionLine(vector<vector<int>>& points) {
        set<pair<int, int>> seen;
        int lo = points[0][0], hi = points[0][0];
        for (auto& p : points) {
            seen.insert({p[0], p[1]});
            lo = min(lo, p[0]);
            hi = max(hi, p[0]);
        }
        // The line sits at (lo + hi) / 2, so a point at x mirrors to lo + hi - x.
        int total = lo + hi;
        for (auto& p : points) {
            if (!seen.count({total - p[0], p[1]})) return false;
        }
        return true;
    }
};
