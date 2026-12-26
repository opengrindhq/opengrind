#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumScore(vector<int>& nums, int k) {
        const long long MOD = 1000000007LL;
        int n = nums.size();
        int top = *max_element(nums.begin(), nums.end());
        vector<int> omega(top + 1, 0);
        for (int p = 2; p <= top; p++)
            if (omega[p] == 0)
                for (int m = p; m <= top; m += p) omega[m]++;

        vector<int> score(n);
        for (int i = 0; i < n; i++) score[i] = omega[nums[i]];

        vector<long long> times(n);
        for (int i = 0; i < n; i++) {
            int lo = i;
            while (lo > 0 && score[lo - 1] < score[i]) lo--;
            int hi = i;
            while (hi < n - 1 && score[hi + 1] <= score[i]) hi++;
            long long starts = i - lo + 1;
            long long ends = hi - i + 1;
            long long blocks = starts * ends;  // any start goes with any end
            times[i] = blocks;
        }

        vector<int> order(n);
        for (int i = 0; i < n; i++) order[i] = i;
        sort(order.begin(), order.end(), [&](int a, int b) { return nums[a] > nums[b]; });

        long long result = 1;
        long long remaining = k;
        for (int i : order) {
            if (remaining == 0) break;
            long long take = min(remaining, times[i]);
            result = result * powmod(nums[i], take, MOD) % MOD;
            remaining -= take;
        }
        return (int)result;
    }

private:
    long long powmod(long long base, long long exp, long long mod) {
        long long r = 1;
        base %= mod;
        while (exp > 0) {
            if (exp & 1) r = r * base % mod;
            base = base * base % mod;
            exp >>= 1;
        }
        return r;
    }
};
