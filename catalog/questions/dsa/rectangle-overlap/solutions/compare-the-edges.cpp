#include <vector>
using namespace std;

class Solution {
    bool shareStretch(int start1, int end1, int start2, int end2) {
        // The second span may lie wholly before the first, or wholly after it. Meeting at one point counts as apart.
        bool notBefore = start1 < end2;
        bool notAfter = start2 < end1;
        return notBefore && notAfter;
    }

public:
    bool isRectangleOverlap(vector<int>& rec1, vector<int>& rec2) {
        int left1 = rec1[0], bottom1 = rec1[1], right1 = rec1[2], top1 = rec1[3];
        int left2 = rec2[0], bottom2 = rec2[1], right2 = rec2[2], top2 = rec2[3];
        bool across = shareStretch(left1, right1, left2, right2);
        bool up = shareStretch(bottom1, top1, bottom2, top2);
        return across && up;
    }
};
