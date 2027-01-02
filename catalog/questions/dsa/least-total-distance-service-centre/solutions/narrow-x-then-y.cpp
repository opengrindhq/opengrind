#include <algorithm>
#include <cmath>
#include <vector>
using namespace std;

class Solution {
    static constexpr int ROUNDS = 60;  // each round keeps two thirds of a range

    double totalAt(const vector<vector<int>>& positions, double x, double y) {
        double sum = 0;
        for (auto& p : positions) sum += std::hypot(p[0] - x, p[1] - y);
        return sum;
    }

    // The smallest total for a centre anywhere on the vertical line at x.
    double bestOnLine(const vector<vector<int>>& positions, double x) {
        double low = positions[0][1], high = positions[0][1];
        for (auto& p : positions) {
            low = min(low, (double)p[1]);
            high = max(high, (double)p[1]);
        }
        for (int round = 0; round < ROUNDS; round++) {
            double a = low + (high - low) / 3;
            double b = high - (high - low) / 3;
            if (totalAt(positions, x, a) <= totalAt(positions, x, b)) high = b;
            else low = a;
        }
        return totalAt(positions, x, (low + high) / 2);
    }

public:
    double getMinDistSum(vector<vector<int>>& positions) {
        double low = positions[0][0], high = positions[0][0];
        for (auto& p : positions) {
            low = min(low, (double)p[0]);
            high = max(high, (double)p[0]);
        }
        for (int round = 0; round < ROUNDS; round++) {
            double a = low + (high - low) / 3;
            double b = high - (high - low) / 3;
            if (bestOnLine(positions, a) <= bestOnLine(positions, b)) high = b;
            else low = a;
        }
        return bestOnLine(positions, (low + high) / 2);
    }
};
