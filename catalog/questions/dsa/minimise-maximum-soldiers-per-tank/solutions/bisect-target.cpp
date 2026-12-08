#include <algorithm>
#include <cmath>
#include <vector>
using namespace std;

class Solution {
public:
    double minMaxRatio(vector<int>& soldiers, int tanks) {
        double lo = 0, hi = *max_element(soldiers.begin(), soldiers.end());
        for (int iter = 0; iter < 100; iter++) {
            double mid = (lo + hi) / 2;
            long long need = 0;
            for (int s : soldiers) need += (long long)ceil(s / mid);
            if (need <= tanks) hi = mid; else lo = mid;
        }
        return hi;
    }
};
