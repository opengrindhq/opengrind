#include <algorithm>
using namespace std;

class Solution {
    // The number from low to high that is closest to value.
    long long clamp(long long value, long long low, long long high) {
        return min(max(value, low), high);
    }

public:
    bool checkOverlap(int radius, int xCenter, int yCenter, int x1, int y1, int x2, int y2) {
        long long limit = (long long)radius * radius;
        // The rectangle's nearest point to the centre, one direction at a time.
        long long nearestX = clamp(xCenter, x1, x2);
        long long nearestY = clamp(yCenter, y1, y2);
        long long dx = nearestX - xCenter;
        long long dy = nearestY - yCenter;
        long long squared = dx * dx + dy * dy;
        return squared <= limit;
    }
};
