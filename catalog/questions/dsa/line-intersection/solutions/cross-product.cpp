#include <vector>
using namespace std;

class Solution {
public:
    vector<double> lineIntersection(vector<int>& a, vector<int>& b, vector<int>& p, vector<int>& q) {
        long long abx = b[0] - a[0], aby = b[1] - a[1];
        long long pqx = q[0] - p[0], pqy = q[1] - p[1];
        long long apx = p[0] - a[0], apy = p[1] - a[1];
        // How far off PQ the walk starts, and how much of that one step of AB closes.
        long long off = cross(apx, apy, pqx, pqy);
        long long closes = cross(abx, aby, pqx, pqy);
        if (closes == 0) return {-1.0, -1.0};
        double steps = (double)off / closes;
        double x = a[0] + steps * abx, y = a[1] + steps * aby;
        return {x, y};
    }

private:
    // Twice the area of the triangle between two arrows, with a sign for the side.
    long long cross(long long ux, long long uy, long long vx, long long vy) {
        return ux * vy - uy * vx;
    }
};
