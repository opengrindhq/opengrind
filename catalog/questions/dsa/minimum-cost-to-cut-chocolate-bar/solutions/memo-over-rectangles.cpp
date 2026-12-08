#include <algorithm>
#include <climits>
#include <functional>
#include <vector>
using namespace std;

class Solution {
public:
    int minCutCost(int n, int m, int k) {
        int width = m + 1, kinds = n * m + 1;
        vector<long long> memo((n + 1) * (m + 1) * kinds, -1);
        function<long long(int, int, int)> cut = [&](int h, int w, int kk) -> long long {
            if (kk == 0 || kk == h * w) return 0;
            long long &slot = memo[(h * width + w) * kinds + kk];
            if (slot >= 0) return slot;
            long long best = LLONG_MAX;
            for (int i = 1; i < h; i++) {
                long long cost = (long long)w * w;
                for (int a = 0; a <= i * w; a++) {
                    int b = kk - a;
                    if (b < 0 || b > (h - i) * w) continue;
                    best = min(best, cost + cut(i, w, a) + cut(h - i, w, b));
                }
            }
            for (int j = 1; j < w; j++) {
                long long cost = (long long)h * h;
                for (int a = 0; a <= h * j; a++) {
                    int b = kk - a;
                    if (b < 0 || b > h * (w - j)) continue;
                    best = min(best, cost + cut(h, j, a) + cut(h, w - j, b));
                }
            }
            slot = best;
            return best;
        };
        return (int)cut(n, m, k);
    }
};
