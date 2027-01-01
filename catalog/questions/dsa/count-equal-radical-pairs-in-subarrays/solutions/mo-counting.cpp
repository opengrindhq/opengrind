#include <algorithm>
#include <cmath>
#include <map>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    static int radical(int x) {
        int r = 1;
        for (int p = 2; p * p <= x; p++) {
            if (x % p == 0) {
                r *= p;
                while (x % p == 0) x /= p;
            }
        }
        return x > 1 ? r * x : r;
    }

    vector<long long> countPairs(vector<int>& a, vector<int>& left, vector<int>& right) {
        int n = a.size(), q = left.size();
        map<int, int> ids;
        vector<int> rads(n), key(n);
        for (int i = 0; i < n; i++) {
            rads[i] = radical(a[i]);
            if (!ids.count(rads[i])) {
                int id = ids.size();
                ids[rads[i]] = id;
            }
            key[i] = ids[rads[i]];
        }
        int block = max(1, (int)sqrt((double)n));
        vector<int> order(q);
        iota(order.begin(), order.end(), 0);
        sort(order.begin(), order.end(), [&](int x, int y) {
            int bx = left[x] / block, by = left[y] / block;
            if (bx != by) return bx < by;
            return bx % 2 == 0 ? right[x] < right[y] : right[x] > right[y];
        });
        vector<int> cnt(ids.size(), 0);
        vector<long long> ans(q, 0);
        long long cur = 0;
        int cl = 0, cr = -1;
        for (int idx : order) {
            int l = left[idx], r = right[idx];
            while (cr < r) {
                cr++;
                int i = cr;
                int k = key[i];
                int same = cnt[k];
                cur += same;
                cnt[k] = same + 1;
            }
            while (cl > l) {
                cl--;
                int i = cl;
                int k = key[i];
                int same = cnt[k];
                cur += same;
                cnt[k] = same + 1;
            }
            while (cr > r) {
                int i = cr;
                int k = key[i];
                int same = cnt[k] - 1;
                cur -= same;
                cnt[k] = same;
                cr--;
            }
            while (cl < l) {
                int i = cl;
                int k = key[i];
                int same = cnt[k] - 1;
                cur -= same;
                cnt[k] = same;
                cl++;
            }
            ans[idx] = cur;
        }
        return ans;
    }
};
