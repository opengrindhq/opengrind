#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    double champagneTower(int poured, int queryRow, int queryGlass) {
        vector<double> inflow(1, (double)poured);
        for (int r = 0; r < queryRow; r++) {
            vector<double> outflow(inflow.size() + 1, 0.0);
            for (size_t c = 0; c < inflow.size(); c++) {
                double half = max(0.0, inflow[c] - 1.0) / 2;
                outflow[c] += half;
                outflow[c + 1] += half;
            }
            inflow = outflow;
        }
        return min(1.0, inflow[queryGlass]);
    }
};
