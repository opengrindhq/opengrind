#include <cmath>
using namespace std;

class Solution {
public:
    double pointSegmentDistance(int px, int py, int ax, int ay, int bx, int by) {
        auto distanceAt = [&](double fraction) {
            double x = ax + fraction * (bx - ax);
            double y = ay + fraction * (by - ay);
            return hypot(px - x, py - y);
        };

        double left = 0, right = 1;
        for (int round = 0; round < 100; round++) {
            double third = (right - left) / 3;
            double first = left + third;
            double second = right - third;
            if (distanceAt(first) < distanceAt(second)) right = second;
            else left = first;
        }
        return distanceAt((left + right) / 2);
    }
};
