#include <vector>
using namespace std;

class Solution {
public:
    vector<double> lineIntersection(vector<int>& a, vector<int>& b, vector<int>& p, vector<int>& q) {
        long long d1x = b[0] - a[0], d1y = b[1] - a[1];
        long long d2x = q[0] - p[0], d2y = q[1] - p[1];
        long long denom = d1x * d2y - d1y * d2x;
        if (denom == 0) return {-1.0, -1.0};
        double t = (double)((p[0] - a[0]) * d2y - (p[1] - a[1]) * d2x) / denom;
        return {a[0] + t * d1x, a[1] + t * d1y};
    }
};
