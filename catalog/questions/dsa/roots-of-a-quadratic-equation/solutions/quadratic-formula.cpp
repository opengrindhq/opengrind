#include <cmath>
#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> solveQuadratic(int a, int b, int c) {
        long long d = (long long)b * b - 4LL * a * c;
        if (d < 0) return {-1, -1};
        double s = sqrt((double)d);
        double r1 = (-b + s) / (2.0 * a);
        double r2 = (-b - s) / (2.0 * a);
        return {(int)floor(max(r1, r2)), (int)floor(min(r1, r2))};
    }
};
