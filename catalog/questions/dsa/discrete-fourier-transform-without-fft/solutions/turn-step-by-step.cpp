#include <cmath>
#include <vector>
using namespace std;

class Solution {
public:
    vector<double> dft(vector<double>& x) {
        int n = x.size();
        const double PI = acos(-1.0);
        vector<double> out;
        for (int k = 0; k < n; k++) {
            // One turn for this output: k parts of a circle cut into n, clockwise.
            double turnRe = cos(-2 * PI * k / n);
            double turnIm = sin(-2 * PI * k / n);
            double totalRe = 0;
            double totalIm = 0;
            for (int t = 0; t < n; t++) {
                double re = x[t];
                double im = 0;
                for (int i = 0; i < t; i++) {
                    double oldRe = re;
                    re = oldRe * turnRe - im * turnIm;
                    im = oldRe * turnIm + im * turnRe;
                }
                totalRe += re;
                totalIm += im;
            }
            out.push_back(totalRe);
            out.push_back(totalIm);
        }
        return out;
    }
};
