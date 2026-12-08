#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maximizeWin(vector<int>& prizePositions, int k) {
        const vector<int>& xs = prizePositions;  // sorted
        int n = xs.size();
        // cnt[i]: prizes a window starting at xs[i] covers, counting from index i onward.
        vector<int> cnt(n), best(n);
        int r = 0;
        for (int i = 0; i < n; i++) {
            r = max(r, i);
            while (r < n && (long long)xs[r] <= (long long)xs[i] + k) r++;
            cnt[i] = r - i;
        }
        int run = 0;
        for (int i = 0; i < n; i++) {
            run = max(run, cnt[i]);
            best[i] = run;
        }
        int ans = 0;
        for (int i = 0; i < n; i++) {
            // Windows starting before xs[i] - k end before xs[i] starts.
            long long limit = (long long)xs[i] - k;
            int t = (int)(lower_bound(xs.begin(), xs.end(), limit) - xs.begin()) - 1;
            int before = t >= 0 ? best[t] : 0;
            ans = max(ans, cnt[i] + before);
        }
        return ans;
    }
};
