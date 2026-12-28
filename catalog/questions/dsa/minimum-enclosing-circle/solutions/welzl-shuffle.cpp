#include <algorithm>
#include <cmath>
#include <random>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<double> minEnclosingCircle(vector<int>& xs, vector<int>& ys) {
        int n = xs.size();
        vector<pair<double, double>> p(n);
        for (int i = 0; i < n; i++) p[i] = {(double)xs[i], (double)ys[i]};
        mt19937 rng(7);
        shuffle(p.begin(), p.end(), rng);
        const double eps = 1e-7;
        double cx = p[0].first, cy = p[0].second, r = 0;
        for (int i = 1; i < n; i++) {
            double px = p[i].first, py = p[i].second;
            double dist = hypot(px - cx, py - cy);
            if (dist <= r + eps) continue;
            cx = px; cy = py; r = 0;
            for (int j = 0; j < i; j++) {
                double qx = p[j].first, qy = p[j].second;
                dist = hypot(qx - cx, qy - cy);
                if (dist <= r + eps) continue;
                cx = (px + qx) / 2; cy = (py + qy) / 2;
                r = hypot(px - qx, py - qy) / 2;
                for (int k = 0; k < j; k++) {
                    double sx = p[k].first, sy = p[k].second;
                    dist = hypot(sx - cx, sy - cy);
                    if (dist <= r + eps) continue;
                    double d = 2 * (px * (qy - sy) + qx * (sy - py) + sx * (py - qy));
                    if (fabs(d) < 1e-12) continue;
                    double a2 = px * px + py * py, b2 = qx * qx + qy * qy, c2 = sx * sx + sy * sy;
                    cx = (a2 * (qy - sy) + b2 * (sy - py) + c2 * (py - qy)) / d;
                    cy = (a2 * (sx - qx) + b2 * (px - sx) + c2 * (qx - px)) / d;
                    r = hypot(px - cx, py - cy);
                }
            }
        }
        return {cx, cy, r};
    }
};
