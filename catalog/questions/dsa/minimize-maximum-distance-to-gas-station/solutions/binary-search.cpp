#include <cmath>
#include <vector>
using namespace std;

class Solution {
public:
    double minMaxDistance(vector<int>& positions, int k) {
        double low = 0, high = positions.back() - positions.front();
        for (int iter = 0; iter < 100; iter++) {
            double mid = (low + high) / 2;
            long long needed = 0;
            for (size_t i = 1; i < positions.size(); i++)
                needed += (long long)ceil((positions[i] - positions[i - 1]) / mid) - 1;
            if (needed <= k) high = mid;
            else low = mid;
        }
        return high;
    }
};
