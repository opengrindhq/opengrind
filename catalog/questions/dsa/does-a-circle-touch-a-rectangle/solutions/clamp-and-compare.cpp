#include <algorithm>
using namespace std;

class Solution {
public:
    bool checkOverlap(int radius, int xCenter, int yCenter, int x1, int y1, int x2, int y2) {
        // The rectangle point nearest the centre: each coordinate is held inside the rectangle's range.
        long long nearestX = min(max(xCenter, x1), x2);
        long long nearestY = min(max(yCenter, y1), y2);
        long long dx = nearestX - xCenter;
        long long dy = nearestY - yCenter;
        return dx * dx + dy * dy <= (long long)radius * radius;
    }
};
