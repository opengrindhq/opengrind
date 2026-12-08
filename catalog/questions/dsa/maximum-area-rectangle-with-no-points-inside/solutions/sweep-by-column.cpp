#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxRectangleArea(vector<int>& x_coord, vector<int>& y_coord) {
        int n = x_coord.size();
        vector<int> ys(y_coord);
        sort(ys.begin(), ys.end());
        ys.erase(unique(ys.begin(), ys.end()), ys.end());
        int m = ys.size();
        int size = 1;
        while (size < m) size *= 2;
        // tree holds, for each range of heights, the latest x line where a point sat there (-1 for none).
        vector<long long> tree(2 * size, -1);
        vector<long long> last(m, -1);
        vector<int> order(n);
        for (int k = 0; k < n; k++) order[k] = k;
        sort(order.begin(), order.end(), [&](int a, int b) {
            if (x_coord[a] != x_coord[b]) return x_coord[a] < x_coord[b];
            return y_coord[a] < y_coord[b];
        });
        auto indexOf = [&](int y) {
            return (int)(lower_bound(ys.begin(), ys.end(), y) - ys.begin());
        };
        long long best = -1;
        int i = 0;
        while (i < n) {
            int X = x_coord[order[i]];
            int j = i;
            while (j < n && x_coord[order[j]] == X) j++;
            for (int t = i; t + 1 < j; t++) {
                int a = order[t], b = order[t + 1];
                int ia = indexOf(y_coord[a]), ib = indexOf(y_coord[b]);
                long long left = last[ia];
                if (left < 0 || last[ib] != left) continue;
                long long top = -1;
                int lo = ia + 1 + size, hi = ib + size;
                while (lo < hi) {
                    if (lo & 1) top = max(top, tree[lo++]);
                    if (hi & 1) top = max(top, tree[--hi]);
                    lo >>= 1;
                    hi >>= 1;
                }
                if (top >= left) continue;
                long long area = (long long)(X - left) * (y_coord[b] - y_coord[a]);
                best = max(best, area);
            }
            for (int t = i; t < j; t++) {
                int idx = indexOf(y_coord[order[t]]);
                last[idx] = X;
                for (int node = idx + size; node > 0; node >>= 1) tree[node] = X;
            }
            i = j;
        }
        return best;
    }
};
