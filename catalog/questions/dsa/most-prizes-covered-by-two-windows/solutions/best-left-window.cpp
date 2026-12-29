#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maximizeWin(vector<int>& prizePositions, int k) {
        const vector<int>& xs = prizePositions;  // sorted
        int n = xs.size();
        // cnt[i]: prizes a window starting at xs[i] covers, counting from index i onward.
        vector<int> cnt(n);
        int r = 0;  // the first prize past the window
        for (int i = 0; i < n; i++) {
            int start = xs[i];
            int end = start + k;  // at most 2 * 10^9, which fits in an int
            r = max(r, i);
            while (r < n && xs[r] <= end) r++;
            cnt[i] = r - i;
        }
        // best[j]: the most prizes one window covers when it starts at index 0 through j.
        vector<int> best(n);
        int top = 0;
        for (int j = 0; j < n; j++) {
            top = max(top, cnt[j]);
            best[j] = top;
        }
        int ans = 0;
        for (int later = 0; later < n; later++) {
            // The earlier window ends before xs[later] only if it starts before this limit.
            int limit = xs[later] - k;
            int t = (int)(lower_bound(xs.begin(), xs.end(), limit) - xs.begin()) - 1;  // the last prize it may start at
            int before = t >= 0 ? best[t] : 0;
            int total = cnt[later] + before;
            ans = max(ans, total);
        }
        return ans;
    }
};
