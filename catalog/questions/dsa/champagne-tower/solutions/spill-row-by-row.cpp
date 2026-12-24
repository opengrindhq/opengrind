#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    double champagneTower(int poured, int queryRow, int queryGlass) {
        vector<double> inflow(1, (double)poured);  // everything that arrives in each glass of row r
        for (int r = 0; r < queryRow; r++) {
            vector<double> below(r + 2, 0.0);
            for (int c = 0; c <= r; c++) {
                double arrived = inflow[c];
                double extra = max(0.0, arrived - 1.0);  // what the glass can't keep
                double half = extra / 2;
                below[c] += half;
                below[c + 1] += half;
            }
            inflow = below;
        }
        return min(1.0, inflow[queryGlass]);
    }
};
