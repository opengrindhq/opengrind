#include <algorithm>
#include <climits>
#include <cmath>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int maxPartitionFactor(vector<int>& xs, vector<int>& ys) {
        int n = xs.size();
        int best = 0;
        // 300 points make more splits than any whole-number type here can count, so the limit is a double.
        double splits = pow(2.0, n - 1);
        // Point 0 stays in group 0: swapping the two groups' names gives the same split.
        // Bit i of the mask says which group point i + 1 is in. Mask 0 would leave group 1 empty.
        for (unsigned long long mask = 1; mask < splits; mask++) {
            vector<int> group(n, 0);
            for (int i = 0; i < n - 1 && i < 64; i++) {
                group[i + 1] = (mask >> i) & 1;
            }
            // The closest two points that share a group.
            int factor = INT_MAX;
            for (int a = 0; a < n; a++) {
                for (int b = a + 1; b < n; b++) {
                    if (group[a] == group[b]) {
                        factor = min(factor, abs(xs[a] - xs[b]) + abs(ys[a] - ys[b]));
                    }
                }
            }
            // With two points there is no such pair, and the factor is 0.
            if (factor == INT_MAX) factor = 0;
            best = max(best, factor);
        }
        return best;
    }
};
