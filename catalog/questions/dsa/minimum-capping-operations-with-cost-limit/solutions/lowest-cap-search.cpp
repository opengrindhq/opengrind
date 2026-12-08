#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minCappingOperations(vector<int>& values, int limit) {
        vector<long long> a(values.begin(), values.end());
        sort(a.begin(), a.end());
        int n = a.size();
        if (a.front() == a.back()) return 0;
        vector<long long> prefix(n + 1, 0);
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + a[i];
        auto totalAfterCap = [&](long long x) {
            int k = upper_bound(a.begin(), a.end(), x) - a.begin();
            return prefix[k] + x * (n - k);
        };
        long long low = a.front(), cap = a.back();
        int ops = 0;
        while (cap > low) {
            long long top = totalAfterCap(cap);
            long long lo = 1, hi = cap - 1;
            while (lo < hi) {
                long long mid = (lo + hi) / 2;
                if (totalAfterCap(mid) >= top - limit) hi = mid;
                else lo = mid + 1;
            }
            cap = lo;
            ops++;
        }
        return ops;
    }
};
