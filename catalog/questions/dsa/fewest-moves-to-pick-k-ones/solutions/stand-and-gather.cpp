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
            int b = lower_bound(ones.begin(), ones.end(), a) - ones.begin();
            bool isOne = b < q && ones[b] == a;
            int r = upper_bound(ones.begin(), ones.end(), a) - ones.begin();
            long long dn = INF;
            if (b > 0) dn = a - ones[b - 1];
            if (r < q) dn = min(dn, (long long)ones[r] - a);
            int z = lower_bound(zeros.begin(), zeros.end(), a) - zeros.begin();
            long long dz = INF;
            if (z > 0) dz = a - zeros[z - 1];
            int z2 = upper_bound(zeros.begin(), zeros.end(), a) - zeros.begin();
            if (z2 < (int)zeros.size()) dz = min(dz, (long long)zeros[z2] - a);

            auto nearestSum = [&](long long t) -> long long {
                long long lo = max(0LL, t - (q - b)), hi = min(t, (long long)b);
                while (lo < hi) {
                    long long mid = (lo + hi) / 2;
                    if (a - ones[b - mid - 1] >= (long long)ones[b + t - mid - 1] - a) hi = mid;
                    else lo = mid + 1;
                }
                long long left = lo, right = t - left;
                long long leftSum = prefix[b] - prefix[b - left];
                long long rightSum = prefix[b + right] - prefix[b];
                long long leftMoves = a * left - leftSum;
                long long rightMoves = rightSum - a * right;
                return leftMoves + rightMoves;
            };
            auto solve = [&](long long c, long long jlo, long long jhi) -> long long {
                if (jlo > jhi) return INF;
                // Take t existing ones, nearest first, and created = k - t creations that cost c each.
                long long first = lower_bound(ones.begin(), ones.end(), a - c) - ones.begin();
                long long end = upper_bound(ones.begin(), ones.end(), a + c) - ones.begin();
                long long cnt = end - first;
                long long t = min(max(cnt, jlo), jhi);
                long long created = k - t;
                long long slides = nearestSum(t);
                long long total = slides + created * c;
                return total;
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
