#include <vector>
using namespace std;

class Solution {
public:
    vector<double> lineIntersection(vector<int>& a, vector<int>& b, vector<int>& p, vector<int>& q) {
        int abx = b[0] - a[0], aby = b[1] - a[1];
        if (p[0] == q[0]) {
            // PQ goes straight up, so it has no single height at an x. Read AB's height there.
            if (abx == 0) return {-1.0, -1.0};
            return {(double)p[0], a[1] + (double)aby * (p[0] - a[0]) / abx};
        }
        double gapA = pqAbove(a[0], a[1], p, q);
        double gapB = pqAbove(b[0], b[1], p, q);
        double closes = gapA - gapB;
        if (closes == 0) return {-1.0, -1.0};
        double steps = gapA / closes;
        double x = a[0] + steps * abx, y = a[1] + steps * aby;
        return {x, y};
    }

private:
    // How far line PQ is above the point (x, y). Below zero when PQ is under it.
    double pqAbove(long long x, long long y, vector<int>& p, vector<int>& q) {
        return (double)((p[1] - y) * (q[0] - p[0]) + (q[1] - p[1]) * (x - p[0])) / (q[0] - p[0]);
    }
};
