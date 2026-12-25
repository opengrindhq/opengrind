#include <algorithm>

class Solution {
public:
    int computeArea(int ax1, int ay1, int ax2, int ay2, int bx1, int by1, int bx2, int by2) {
        int count = 0;
        for (int x = std::min(ax1, bx1); x < std::max(ax2, bx2); x++) {
            int inColumn = 0;
            for (int y = std::min(ay1, by1); y < std::max(ay2, by2); y++) {
                // (x, y) is the square's bottom-left corner. The right and top edges are left out.
                bool inA = ax1 <= x && x < ax2 && ay1 <= y && y < ay2;
                bool inB = bx1 <= x && x < bx2 && by1 <= y && y < by2;
                if (inA || inB) {
                    inColumn++;
                }
            }
            count += inColumn;
        }
        return count;
    }
};
