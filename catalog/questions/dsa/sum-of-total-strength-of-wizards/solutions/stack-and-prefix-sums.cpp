#include <vector>
using namespace std;

class Solution {
public:
    int totalStrength(vector<int>& strength) {
        const long long MOD = 1000000007LL;
        int n = strength.size();
        // pre[k] is the sum of the first k strengths. pp[k] is the sum of pre[0] through pre[k - 1].
        vector<long long> pre(n + 1, 0), pp(n + 2, 0);
        for (int k = 0; k < n; k++) pre[k + 1] = (pre[k] + strength[k]) % MOD;
        for (int j = 0; j <= n; j++) pp[j + 1] = (pp[j] + pre[j]) % MOD;

        // left[i]: the nearest strictly weaker wizard on the left, or -1.
        // right[i]: the nearest weaker or equal wizard on the right, or n. Ties stop one side only,
        // so a run with two equal weakest wizards belongs to the rightmost of them.
        vector<int> left(n, -1), right(n, n);
        vector<int> stack;
        for (int i = 0; i < n; i++) {
            while (!stack.empty() && strength[stack.back()] >= strength[i]) {
                int closed = stack.back();
                stack.pop_back();
                right[closed] = i;
            }
            left[i] = stack.empty() ? -1 : stack.back();
            stack.push_back(i);
        }

        long long total = 0;
        for (int w = 0; w < n; w++) {
            int before = left[w], after = right[w];
            long long starts = w - before;
            long long ends = after - w;
            // A run from a to b has the sum pre[b + 1] - pre[a]. Wizard w owns every run with
            // before < a <= w <= b < after, so each end counts once per start, and each start once per end.
            // Adding MOD keeps a difference of two remainders from going below zero.
            long long endSum = (pp[after + 1] - pp[w + 1] + MOD) % MOD;
            long long startSum = (pp[w + 1] - pp[before + 1] + MOD) % MOD;
            long long blockSum = ((starts * endSum - ends * startSum) % MOD + MOD) % MOD;
            long long added = strength[w] * blockSum % MOD;
            total = (total + added) % MOD;
        }
        return (int)total;
    }
};
