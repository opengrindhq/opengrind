#include <algorithm>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
    // One number for each point: y stays far below the multiplier, so no two points share a key.
    static long long keyOf(int x, int y) { return x * 1000000007LL + y; }

public:
    bool hasReflectionLine(vector<vector<int>>& points) {
        unordered_set<long long> seen;
        int lo = points[0][0], hi = points[0][0];
        for (auto& p : points) {
            seen.insert(keyOf(p[0], p[1]));
            lo = min(lo, p[0]);
            hi = max(hi, p[0]);
        }
        int total = lo + hi;  // a point's x and its mirror's x add up to this; the line stands at total / 2
        for (auto& p : points) {
            int mirror = total - p[0];
            if (!seen.count(keyOf(mirror, p[1]))) return false;
        }
        return true;
    }
};
