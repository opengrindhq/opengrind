#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    long long minMoves(vector<int>& nums, int k, int maxChanges) {
        int n = nums.size();
        vector<int> ones, zeros;
        for (int i = 0; i < n; i++) {
            if (nums[i] == 1) ones.push_back(i);
            else zeros.push_back(i);
        }
        int q = ones.size();
        vector<long long> prefix(q + 1, 0);
        for (int i = 0; i < q; i++) prefix[i + 1] = prefix[i] + ones[i];
        const long long INF = LLONG_MAX / 4;
        long long best = INF;
        for (int a = 0; a < n; a++) {
            int s = lower_bound(ones.begin(), ones.end(), a) - ones.begin();
            bool isOne = s < q && ones[s] == a;
            int r = upper_bound(ones.begin(), ones.end(), a) - ones.begin();
            long long dn = INF;
            if (s > 0) dn = a - ones[s - 1];
            if (r < q) dn = min(dn, (long long)ones[r] - a);
            int z = lower_bound(zeros.begin(), zeros.end(), a) - zeros.begin();
            long long dz = INF;
            if (z > 0) dz = a - zeros[z - 1];
            int z2 = upper_bound(zeros.begin(), zeros.end(), a) - zeros.begin();
            if (z2 < (int)zeros.size()) dz = min(dz, (long long)zeros[z2] - a);

            auto nearestSum = [&](long long t) -> long long {
                long long lo = max(0LL, t - (q - s)), hi = min(t, (long long)s);
                while (lo < hi) {
                    long long mid = (lo + hi) / 2;
                    if (a - ones[s - mid - 1] >= (long long)ones[s + t - mid - 1] - a) hi = mid;
                    else lo = mid + 1;
                }
                long long left = lo, right = t - left;
                return (long long)a * left - (prefix[s] - prefix[s - left]) + (prefix[s + right] - prefix[s]) - (long long)a * right;
            };
            auto solve = [&](long long c, long long jlo, long long jhi) -> long long {
                if (jlo > jhi) return INF;
                long long cnt = upper_bound(ones.begin(), ones.end(), a + c) - lower_bound(ones.begin(), ones.end(), a - c);
                long long t = min(max(cnt, jlo), jhi);
                return nearestSum(t) + (k - t) * c;
            };

            if (q >= k) best = min(best, nearestSum(k));
            if (dz < INF) best = min(best, solve(1 + dz, max(0LL, (long long)k - maxChanges), min((long long)k, (long long)q)));
            if (dn < dz) {
                long long thr = isOne ? 2 : 1;
                best = min(best, solve(1 + dn, max(thr, (long long)k - maxChanges), min((long long)k, (long long)q)));
            }
        }
        return best;
    }
};
