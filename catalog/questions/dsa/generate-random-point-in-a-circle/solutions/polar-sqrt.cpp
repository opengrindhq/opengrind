#include <cmath>
#include <random>
#include <vector>
using namespace std;

class Solution {
public:
    Solution(double radius, double xCenter, double yCenter)
        : radius(radius), xCenter(xCenter), yCenter(yCenter) {}

    vector<double> randPoint() {
        static mt19937 gen(random_device{}());
        uniform_real_distribution<double> unit(0.0, 1.0);
        // The share of the circle's area that lies nearer the centre than this point.
        double share = unit(gen);
        double distance = radius * sqrt(share);
        double angle = 2 * M_PI * unit(gen);
        return {xCenter + distance * cos(angle), yCenter + distance * sin(angle)};
    }

private:
    double radius, xCenter, yCenter;
};
