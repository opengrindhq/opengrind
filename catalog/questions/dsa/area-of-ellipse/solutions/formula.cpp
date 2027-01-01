#include <cmath>
using namespace std;

class Solution {
public:
    double areaOfEllipse(double a, double b) {
        double area = acos(-1.0);  // pi: a circle of radius 1
        for (double stretch : {a, b}) {
            area *= stretch;
        }
        return area;
    }
};
