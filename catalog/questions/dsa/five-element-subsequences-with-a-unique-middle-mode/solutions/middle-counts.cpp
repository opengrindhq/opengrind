#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int subsequencesWithMiddleMode(vector<int>& nums) {
        const long long MOD = 1000000007LL;
        int n = nums.size();
        vector<int> uniq = nums;
        sort(uniq.begin(), uniq.end());
        uniq.erase(unique(uniq.begin(), uniq.end()), uniq.end());
        int d = uniq.size();
        vector<int> a(n);
        for (int i = 0; i < n; i++) a[i] = lower_bound(uniq.begin(), uniq.end(), nums[i]) - uniq.begin();
        vector<long long> total(d, 0), left(d, 0);
        for (int v : a) total[v]++;
        long long answer = 0;
        // Fix the middle pick at position j. Two picks come from the left, two from the right.
        for (int j = 0; j < n; j++) {
            int x = a[j];
            long long lx = left[x];
            long long rx = total[x] - lx - 1;
            long long nl = j - lx;
            long long nr = (n - 1 - j) - rx;
            // Sums over the other values: pairs of equal values on each side, and the sums that count
            // pairs of picks with two different values, which the one-copy case needs.
            long long s2l = 0, s2r = 0, a1 = 0, b1 = 0;
            for (int v = 0; v < d; v++) {
                if (v == x) continue;
                long long lv = left[v];
                long long rv = total[v] - lv;
                long long pl = lv * (lv - 1) / 2;
                long long pr = rv * (rv - 1) / 2;
                s2l += pl;
                s2r += pr;
                a1 += lv * ((nr - rv) * (nr - rv - 1) / 2 + pr);
                b1 += rv * ((nl - lv) * (nl - lv - 1) / 2 + pl);
            }
            long long pairL = lx * (lx - 1) / 2;
            long long pairR = rx * (rx - 1) / 2;
            long long pick2L = nl * (nl - 1) / 2;
            long long pick2R = nr * (nr - 1) / 2;
            long long count = pairL * pairR;  // all four picks equal x
            count += pairL * rx * nr + lx * nl * pairR;  // three picks equal x
            count += pairL * pick2R + pick2L * pairR + lx * nl * rx * nr;  // two picks equal x
            count += lx * (a1 - s2r * nl) + rx * (b1 - s2l * nr);  // one pick equals x, the other three differ
            answer += count;
            left[x]++;
        }
        return (int)(answer % MOD);
    }
};
