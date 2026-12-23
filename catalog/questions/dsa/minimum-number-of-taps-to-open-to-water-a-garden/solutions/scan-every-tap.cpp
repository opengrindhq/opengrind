#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minTaps(int n, vector<int>& ranges) {
        int covered = 0, taps = 0;
        while (covered < n) {
            // Look at every tap whose stretch starts inside the watered part, and take the one with the furthest end.
            int best = covered, tap = -1;
            for (int j = 0; j <= n; j++) {
                int r = ranges[j];
                if (j - r <= covered && j + r > best) {
                    best = j + r;
                    tap = j;
                }
            }
            if (tap == -1) return -1;
            // Open that tap.
            covered = min(best, n);
            taps++;
        }
        return taps;
    }
};
