#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minMaxSpread(vector<int>& photos, int k) {
        vector<int> a = photos;
        sort(a.begin(), a.end());
        int n = a.size();
        auto feasible = [&](int limit) {
            vector<int> ok(n + 1, 0), prefix(n + 2, 0);
            ok[0] = 1;
            prefix[1] = 1;
            int lo = 0;
            for (int i = 1; i <= n; i++) {
                if (i >= k) {
                    while (a[i - 1] - a[lo] > limit) lo++;
                    if (lo <= i - k && prefix[i - k + 1] - prefix[lo] > 0) ok[i] = 1;
                }
                prefix[i + 1] = prefix[i] + ok[i];
            }
            return ok[n] == 1;
        };
        int low = 0, high = a[n - 1] - a[0];
        while (low < high) {
            int mid = low + (high - low) / 2;
            if (feasible(mid)) high = mid;
            else low = mid + 1;
        }
        return low;
    }
};
