#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findSubarray(vector<int>& arr) {
        int n = arr.size();
        int sz = 1;
        while (sz < n) sz *= 2;
        const long long NEG = -1000000000000000LL;
        vector<long long> t(2 * sz, NEG), d(2 * sz, 0);
        auto build = [&](int p) {
            while (p > 1) {
                p >>= 1;
                t[p] = max(t[2 * p], t[2 * p + 1]) + d[p];
            }
        };
        auto addRange = [&](int lo, int hi, long long v) {
            int l = lo + sz, r = hi + sz + 1;
            int l0 = l, r0 = r - 1;
            while (l < r) {
                if (l & 1) { t[l] += v; d[l] += v; l++; }
                if (r & 1) { r--; t[r] += v; d[r] += v; }
                l >>= 1;
                r >>= 1;
            }
            build(l0);
            build(r0);
        };
        vector<pair<long long, int>> maxS, minS;
        for (int r = 0; r < n; r++) {
            long long v = arr[r];
            t[sz + r] = r;
            build(sz + r);
            int end = r - 1, start = r;
            while (!maxS.empty() && maxS.back().first < v) {
                pair<long long, int> top = maxS.back();
                maxS.pop_back();
                addRange(top.second, end, v - top.first);
                end = top.second - 1;
                start = top.second;
            }
            maxS.push_back({v, start});
            end = r - 1;
            start = r;
            while (!minS.empty() && minS.back().first > v) {
                pair<long long, int> top = minS.back();
                minS.pop_back();
                addRange(top.second, end, top.first - v);
                end = top.second - 1;
                start = top.second;
            }
            minS.push_back({v, start});
            if (t[1] > r + 1) {
                long long mx = v, mn = v;
                for (int l = r; l >= 0; l--) {
                    mx = max(mx, (long long)arr[l]);
                    mn = min(mn, (long long)arr[l]);
                    if (mx - mn > r - l + 1) return {l + 1, r + 1};
                }
            }
        }
        return {-1, -1};
    }
};
