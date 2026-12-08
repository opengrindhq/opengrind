#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxScore(vector<int>& points, int m) {
        int n = points.size();
        const long long NEG = -(1LL << 62);
        long long cap = (long long)m + 1;
        long long top = *max_element(points.begin(), points.end());

        auto feasible = [&](long long target) -> bool {
            vector<long long> need(n), wgt(n);
            for (int i = 0; i < n; i++) {
                long long visits = (target + points[i] - 1) / points[i];
                need[i] = min(cap, visits);
            }
            for (int i = 0; i < n; i++) wgt[i] = need[i] > 2 ? need[i] - 2 : 0;
            wgt[n - 1] = need[n - 1] > 1 ? need[n - 1] - 1 : 0;
            // su[i]: heaviest independent set on [i, n-1] with cell i not chosen; sc[i]: with it chosen.
            vector<long long> su(n + 1, 0), sc(n + 1, NEG);
            long long nu = 0, nc = NEG;
            for (int i = n - 1; i >= 0; i--) {
                long long newU = max(nu, nc);
                long long newC = wgt[i] + nu;
                nu = newU;
                nc = newC;
                su[i] = nu;
                sc[i] = nc;
            }
            // pu, pc: the same for the prefix [0, e-1] with the weights need - 1
            long long pu = 0, pc = NEG;
            long long base = 2LL * n - 1;
            for (int e = 0; e < n; e++) {
                long long mw = max(pu + max(su[e], sc[e]), pc + su[e]);
                if (base - e + 2 * mw <= m) return true;
                long long v = need[e];
                long long ae = v > 1 ? v - 1 : 0;
                long long newU = max(pu, pc);
                long long newC = pu + ae;
                pu = newU;
                pc = newC;
            }
            return false;
        };

        long long lo = 0, hi = (long long)m * top / n + 1;
        while (hi - lo > 1) {
            long long mid = (lo + hi) / 2;
            if (feasible(mid)) lo = mid;
            else hi = mid;
        }
        return lo;
    }
};
