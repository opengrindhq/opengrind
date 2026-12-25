#include <algorithm>
#include <limits>
#include <vector>
using namespace std;

class Solution {
public:
    double maxAverage(vector<int>& nums, int k) {
        int n = (int)nums.size();
        // Shift every entry down by the guess. A run of at least k entries whose average reaches the
        // guess has a sum of at least zero after the shift.
        auto reaches = [&](double guess) {
            vector<double> prefix(n + 1, 0.0);
            for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i] - guess;
            double lowest = numeric_limits<double>::infinity();
            for (int i = k; i <= n; i++) {
                lowest = min(lowest, prefix[i - k]);
                double total = prefix[i] - lowest;
                if (total >= 0) return true;
            }
            return false;
        };
        double lo = *min_element(nums.begin(), nums.end());
        double hi = *max_element(nums.begin(), nums.end());
        for (int iter = 0; iter < 60; iter++) {
            double mid = (lo + hi) / 2;
            if (reaches(mid)) {
                lo = mid;
            } else {
                hi = mid;
            }
        }
        return lo;
    }
};
