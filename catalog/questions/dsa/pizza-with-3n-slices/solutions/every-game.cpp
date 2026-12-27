#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSizeSlices(vector<int>& slices) {
        int m = slices.size();
        if (m == 0) return 0;
        int best = 0;
        // Try every slice as this round's pick, then play every game on the slices left.
        for (int first = 0; first < m; first++) {
            int size = slices[first];
            // Alice takes slice (first - 1 + m) % m and Bob takes slice (first + 1) % m.
            // What is left, clockwise, starting just after Bob's slice.
            vector<int> left;
            for (int k = 2; k < m - 1; k++) left.push_back(slices[(first + k) % m]);
            int rest = maxSizeSlices(left);
            int total = size + rest;
            best = max(best, total);
        }
        return best;
    }
};
