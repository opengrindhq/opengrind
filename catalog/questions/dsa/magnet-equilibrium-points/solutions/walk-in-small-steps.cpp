#include <vector>
using namespace std;

class Solution {
    static constexpr double STEPS_PER_UNIT = 1000; // one step is 0.001

public:
    vector<double> magnetEquilibria(vector<int>& positions) {
        vector<double> result;
        int n = positions.size();
        for (int i = 0; i + 1 < n; i++) {
            double x = positions[i + 1];
            for (int step = 1; step < (positions[i + 1] - positions[i]) * STEPS_PER_UNIT; step++) {
                x = positions[i] + step / STEPS_PER_UNIT;
                double left = 0, right = 0;
                for (int j = 0; j <= i; j++) left += 1 / (x - positions[j]);
                for (int j = i + 1; j < n; j++) right += 1 / (positions[j] - x);
                if (left <= right) break;
            }
            // The sides changed over during the last step, so take the middle of it.
            result.push_back(x - 0.5 / STEPS_PER_UNIT);
        }
        return result;
    }
};
