#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
    // One number for each point: y stays far below the multiplier, so no two points share a key.
    static long long keyOf(int x, int y) { return x * 1000000007LL + y; }

public:
    bool hasReflectionLine(vector<vector<int>>& points) {
        unordered_set<long long> seen;
        for (auto& p : points) seen.insert(keyOf(p[0], p[1]));
        int firstX = points[0][0];
        for (auto& other : points) {
            int total = firstX + other[0];  // this line stands at total / 2
            int matched = 0;
            for (auto& p : points) {
                int mirror = total - p[0];
                if (!seen.count(keyOf(mirror, p[1]))) break;
                matched++;
            }
            if (matched == (int)points.size()) return true;
        }
        return false;
    }
};
