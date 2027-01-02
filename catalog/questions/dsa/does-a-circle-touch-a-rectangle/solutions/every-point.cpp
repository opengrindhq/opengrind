#include <algorithm>
#include <climits>
using namespace std;

class Solution {
public:
    bool checkOverlap(int radius, int xCenter, int yCenter, int x1, int y1, int x2, int y2) {
        long long limit = (long long)radius * radius;
        long long smallest = LLONG_MAX;
        // The corners and the centre are whole numbers, so the rectangle's nearest point is one too.
        for (long long x = x1; x <= x2; x++) {
            for (long long y = y1; y <= y2; y++) {
                long long dx = x - xCenter;
                long long dy = y - yCenter;
                long long squared = dx * dx + dy * dy;
                smallest = min(smallest, squared);
            }
        }
        return smallest <= limit;
    }
};
