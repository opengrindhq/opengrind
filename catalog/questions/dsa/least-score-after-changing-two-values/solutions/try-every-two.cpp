#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int leastScore(vector<int>& values) {
        int n = values.size();
        int best = INT_MAX;
        for (int first = 0; first < n - 1; first++) {
            for (int second = first + 1; second < n; second++) {
                int lowest = INT_MAX;
                int highest = INT_MIN;
                for (int k = 0; k < n; k++) {
                    if (k == first || k == second) continue;
                    lowest = min(lowest, values[k]);
                    highest = max(highest, values[k]);
                }
                int spread = highest - lowest;
                best = min(best, spread);
            }
        }
        // The changed values copy a kept one, so the low score is 0 and the spread is the whole score.
        return best;
    }
};
