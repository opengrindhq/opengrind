#include <cmath>
#include <vector>
using namespace std;

class Solution {
public:
    int largestCombination(vector<int>& candidates) {
        // Try every non-empty group of entries, and keep the largest one whose AND is above 0.
        int n = candidates.size();
        double groups = pow(2, n);
        int best = 0;
        for (long long mask = 1; mask < groups; mask++) {
            int acc = -1;
            int size = 0;
            for (int i = 0; i < n; i++) {
                if (mask >> i & 1) {
                    acc &= candidates[i];
                    size++;
                }
            }
            if (acc > 0 && size > best) best = size;
        }
        return best;
    }
};
