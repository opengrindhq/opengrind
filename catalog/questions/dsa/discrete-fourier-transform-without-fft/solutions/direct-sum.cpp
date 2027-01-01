#include <cmath>
#include <vector>
using namespace std;

class Solution {
public:
    vector<double> dft(vector<double>& x) {
        int n = x.size();
        const double PI = acos(-1.0);
        vector<double> out(2 * n, 0.0);
        for (int k = 0; k < n; k++) {
            for (int t = 0; t < n; t++) {
                int parts = k * t;
                double angle = -2 * PI * parts / n;
                out[2 * k] += x[t] * cos(angle);
                out[2 * k + 1] += x[t] * sin(angle);
            }
        }
        return out;
    }
};
