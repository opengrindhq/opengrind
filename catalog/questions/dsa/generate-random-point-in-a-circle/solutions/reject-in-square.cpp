#include <random>
#include <vector>
using namespace std;

class Solution {
public:
    Solution(double radius, double xCenter, double yCenter)
        : radius(radius), xCenter(xCenter), yCenter(yCenter) {}

    vector<double> randPoint() {
        static mt19937 gen(random_device{}());
        uniform_real_distribution<double> side(-radius, radius);
        double limit = radius * radius;
        while (true) {
            // A point of the square around the circle, measured from the centre.
            double x = side(gen);
            double y = side(gen);
            double squared = x * x + y * y;
            if (squared <= limit) return {xCenter + x, yCenter + y};
        }
    }

private:
    double radius, xCenter, yCenter;
};
