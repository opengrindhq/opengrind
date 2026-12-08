#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long minJumpCost(vector<int>& a, vector<int>& b, int k) {
        const int LIMIT = 10000;
        const long long INF = 1000000000000000000LL;
        const int size = 4 * (LIMIT + 1);
        vector<long long> slope(size, 0), icept(size, INF);
        auto addLine = [&](long long m, long long c) {
            int node = 1, lo = 0, hi = LIMIT;
            while (true) {
                int mid = (lo + hi) / 2;
                if (m * mid + c < slope[node] * mid + icept[node]) {
                    swap(m, slope[node]);
                    swap(c, icept[node]);
                }
                if (lo == hi) return;
                if (m * lo + c < slope[node] * lo + icept[node]) {
                    node = 2 * node;
                    hi = mid;
                } else if (m * hi + c < slope[node] * hi + icept[node]) {
                    node = 2 * node + 1;
                    lo = mid + 1;
                } else {
                    return;
                }
            }
        };
        auto lowestAt = [&](long long x) {
            int node = 1, lo = 0, hi = LIMIT;
            long long res = INF;
            while (true) {
                res = min(res, slope[node] * x + icept[node]);
                if (lo == hi) return res;
                int mid = (lo + hi) / 2;
                if (x <= mid) {
                    node = 2 * node;
                    hi = mid;
                } else {
                    node = 2 * node + 1;
                    lo = mid + 1;
                }
            }
        };
        int n = a.size();
        vector<long long> best(n, INF);
        best[0] = 0;
        for (int t = 0; t < k; t++) {
            fill(slope.begin(), slope.end(), 0);
            fill(icept.begin(), icept.end(), INF);
            vector<long long> nxt = best;
            for (int j = 0; j < n; j++) {
                long long aj = a[j];
                if (j > 0) {
                    long long q = lowestAt(aj);
                    if (q < INF) nxt[j] = min(nxt[j], q + aj * aj + b[j]);
                }
                if (best[j] < INF) addLine(-2 * aj, best[j] + aj * aj);
            }
            best = nxt;
        }
        return best[n - 1];
    }
};
