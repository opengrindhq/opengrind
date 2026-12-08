#include <vector>
using namespace std;

class Solution {
public:
    int totalStrength(vector<int>& strength) {
        const long long MOD = 1000000007LL;
        int n = strength.size();
        // pre[k] is the sum of the first k strengths; pp[k] is the sum of pre[0] through pre[k - 1].
        vector<long long> pre(n + 1, 0), pp(n + 2, 0);
        for (int k = 0; k < n; k++) pre[k + 1] = (pre[k] + strength[k]) % MOD;
        for (int k = 0; k <= n; k++) pp[k + 1] = (pp[k] + pre[k]) % MOD;

        // left: nearest strictly weaker wizard on the left, or -1. right: nearest weaker or equal one on the right, or n.
        vector<int> left(n, -1), right(n, n);
        vector<int> open;
        for (int i = 0; i < n; i++) {
            while (!open.empty() && strength[open.back()] >= strength[i]) {
                right[open.back()] = i;
                open.pop_back();
            }
            left[i] = open.empty() ? -1 : open.back();
            open.push_back(i);
        }

        long long total = 0;
        for (int i = 0; i < n; i++) {
            int l = left[i], r = right[i];
            long long countLeft = i - l, countRight = r - i;
            long long ends = ((pp[r + 1] - pp[i + 1]) % MOD + MOD) % MOD;
            long long starts = ((pp[i + 1] - pp[l + 1]) % MOD + MOD) % MOD;
            long long spread = ((countLeft * ends - countRight * starts) % MOD + MOD) % MOD;
            total = (total + strength[i] * spread) % MOD;
        }
        return (int)total;
    }
};
