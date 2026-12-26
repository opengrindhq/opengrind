#include <algorithm>

class Solution {
    int area(int x1, int y1, int x2, int y2) {
        return (x2 - x1) * (y2 - y1);
    }

public:
    int computeArea(int ax1, int ay1, int ax2, int ay2, int bx1, int by1, int bx2, int by2) {
        int areaA = area(ax1, ay1, ax2, ay2);
        int areaB = area(bx1, by1, bx2, by2);
        int total = areaA + areaB;

        // The shared part starts where the later rectangle starts and ends where the earlier one ends.
        int left = std::max(ax1, bx1), right = std::min(ax2, bx2);
        int bottom = std::max(ay1, by1), top = std::min(ay2, by2);
        // A negative side is a gap between the rectangles, so nothing is shared.
        int sharedWidth = std::max(0, right - left);
        int sharedHeight = std::max(0, top - bottom);
        int sharedArea = sharedWidth * sharedHeight;

        int covered = total - sharedArea;
        return covered;
    }
};
