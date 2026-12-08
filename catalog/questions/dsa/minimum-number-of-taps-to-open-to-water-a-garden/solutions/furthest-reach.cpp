#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minTaps(int n, vector<int>& ranges) {
        // best[s] is the furthest end, clamped to the garden, of any tap whose stretch starts at s.
        vector<int> best(n + 1, 0);
        for (int j = 0; j <= n; j++) {
            int start = max(0, j - ranges[j]);
            int end = min(n, j + ranges[j]);
            best[start] = max(best[start], end);
        }
        int taps = 0, covered = 0, far = 0, i = 0;
        while (covered < n) {
            while (i <= covered) {
                far = max(far, best[i]);
                i++;
            }
            if (far <= covered) return -1;
            taps++;
            covered = far;
        }
        return taps;
    }
};
