#include <cmath>
using namespace std;

class Solution {
    double stripSum(double a, double b, int strips) {
        double width = 2 * a / strips;
        double heights = 0;
        for (int i = 0; i < strips; i++) {
            // How far along the strip's middle is: -1 at the left tip, 0 at the centre, 1 at the right tip.
            double across = (2.0 * i + 1) / strips - 1;
            double height = 2 * b * sqrt(1 - across * across);
            heights += height;
        }
        return width * heights;
    }

public:
    double areaOfEllipse(double a, double b) {
        int strips = 4;
        double area = stripSum(a, b, strips);
        double change = area;
        double limit = area * 1e-6;
        while (change > limit) {
            strips *= 4;
            double finer = stripSum(a, b, strips);
            change = fabs(area - finer);
            area = finer;
            limit = area * 1e-6;
        }
        return area;
    }
};
