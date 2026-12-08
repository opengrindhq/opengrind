#include <algorithm>
#include <climits>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    long long minOperations(vector<int>& a, vector<int>& b) {
        sort(a.begin(), a.end());
        sort(b.begin(), b.end());
        int n = a.size();
        vector<long long> pre(n + 1, 0), suf(n + 1, 0);
        for (int t = 0; t < n; t++) pre[t + 1] = pre[t] + llabs((long long)a[t] - b[t]);
        for (int t = n - 2; t >= 0; t--) suf[t] = suf[t + 1] + llabs((long long)a[t + 1] - b[t + 2]);
        long long best = LLONG_MAX;
        for (int k = 0; k < n; k++) {
            long long cost = pre[k] + suf[k] + max(a[k], b[k + 1]) - min(a[k], b[k]);
            best = min(best, cost);
        }
        return best + 1;
    }
};
