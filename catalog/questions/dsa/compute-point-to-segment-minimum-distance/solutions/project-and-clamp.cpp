#include <cmath>
#include <cstdlib>
using namespace std;

class Solution {
public:
    double pointSegmentDistance(int px, int py, int ax, int ay, int bx, int by) {
        long long dx = bx - ax, dy = by - ay;
        long long lengthSq = dx * dx + dy * dy;
        long long along = (px - ax) * dx + (py - ay) * dy;
        if (lengthSq == 0 || along <= 0) return hypot((double)(px - ax), (double)(py - ay));
        if (along >= lengthSq) return hypot((double)(px - bx), (double)(py - by));
        long long cross = dx * (py - ay) - dy * (px - ax);
        return (double)llabs(cross) / sqrt((double)lengthSq);
    }
};
