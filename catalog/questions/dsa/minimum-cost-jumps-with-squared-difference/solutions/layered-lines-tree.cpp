#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long minJumpCost(vector<int>& a, vector<int>& b, int k) {
        const int LIMIT = *max_element(a.begin(), a.end());  // nobody asks about a greater height
        const long long INF = 1000000000000000000LL;
        const int size = 4 * (LIMIT + 1);
        // Box 1 covers heights 0 to LIMIT. Boxes 2 * node and 2 * node + 1 cover its two halves.
        // Each box keeps one line, slope * x + icept.
        vector<long long> slope(size, 0), icept(size, INF);
        auto addLine = [&](long long m, long long c) {
            int node = 1, lo = 0, hi = LIMIT;
            while (true) {
                int mid = (lo + hi) / 2;
                long long held = slope[node] * mid + icept[node];
                long long fresh = m * mid + c;
                if (fresh < held) {
                    swap(m, slope[node]);
                    swap(c, icept[node]);
                }
                // m, c is now the line that lost at mid. It can still win on one side only.
                if (lo == hi) return;
                bool winsLeft = m * lo + c < slope[node] * lo + icept[node];
                bool winsRight = m * hi + c < slope[node] * hi + icept[node];
                if (winsLeft) {
                    node = 2 * node;
                    hi = mid;
                } else if (winsRight) {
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
        for (int jump = 1; jump <= k; jump++) {
            fill(slope.begin(), slope.end(), 0);
            fill(icept.begin(), icept.end(), INF);
            vector<long long> nxt = best;
            for (int j = 0; j < n; j++) {
                long long height = a[j];
                if (j > 0) {
                    long long lowest = lowestAt(height);
                    if (lowest < INF) {
                        long long cost = lowest + height * height + b[j];
                        nxt[j] = min(nxt[j], cost);
                    }
                }
                if (best[j] < INF) addLine(-2 * height, best[j] + height * height);
            }
            best = nxt;
        }
        return best[n - 1];
    }
};
