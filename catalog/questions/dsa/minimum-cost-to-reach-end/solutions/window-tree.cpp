#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minCost(vector<int>& arr, int k) {
        int n = arr.size();
        vector<int> order(n);
        for (int i = 0; i < n; i++) order[i] = i;
        sort(order.begin(), order.end(), [&](int x, int y) { return arr[x] < arr[y]; });
        vector<int> values(n), pos(n);
        for (int p = 0; p < n; p++) {
            values[p] = arr[order[p]];
            pos[order[p]] = p;
        }
        int size = 1;
        while (size < n) size *= 2;
        const long long INF = 1000000000000000LL;
        vector<long long> below(2 * size, INF), above(2 * size, INF), dp(n, 0);
        auto update = [&](vector<long long>& tree, int p, long long v) {
            p += size;
            tree[p] = v;
            for (p /= 2; p >= 1; p /= 2) tree[p] = min(tree[2 * p], tree[2 * p + 1]);
        };
        auto query = [&](vector<long long>& tree, int l, int r) {
            long long res = INF;
            l += size;
            r += size;
            while (l < r) {
                if (l & 1) res = min(res, tree[l++]);
                if (r & 1) res = min(res, tree[--r]);
                l >>= 1;
                r >>= 1;
            }
            return res;
        };
        for (int j = 1; j < n; j++) {
            int i = j - 1;
            int height = arr[i];
            update(below, pos[i], dp[i] - height);
            update(above, pos[i], dp[i] + height);
            if (j - 1 - k >= 0) {
                int old = j - 1 - k;
                update(below, pos[old], INF);
                update(above, pos[old], INF);
            }
            int hi = upper_bound(values.begin(), values.end(), arr[j]) - values.begin();
            int lo = lower_bound(values.begin(), values.end(), arr[j]) - values.begin();
            long long under = query(below, 0, hi);
            long long over = query(above, lo, n);
            long long up = under + arr[j];
            long long down = over - arr[j];
            dp[j] = min(up, down);
        }
        return (int)dp[n - 1];
    }
};
