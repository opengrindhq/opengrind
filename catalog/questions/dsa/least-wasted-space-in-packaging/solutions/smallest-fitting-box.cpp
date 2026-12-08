#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minWastedSpace(vector<int>& packages, vector<vector<int>>& boxes) {
        const long long MOD = 1000000007LL;
        sort(packages.begin(), packages.end());
        int n = packages.size();
        vector<long long> prefix(n + 1, 0);
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + packages[i];
        bool found = false;
        long long best = 0;
        for (vector<int> sizes : boxes) {
            sort(sizes.begin(), sizes.end());
            if (sizes.back() < packages.back()) continue;  // the largest package doesn't fit this supplier
            long long waste = 0;
            int start = 0;  // packages before this index are already placed
            for (int b : sizes) {
                // Packages larger than the previous box and at most b use the box b, the smallest that fits them.
                int end = upper_bound(packages.begin(), packages.end(), b) - packages.begin();
                waste += (long long)b * (end - start) - (prefix[end] - prefix[start]);
                start = end;
            }
            best = found ? min(best, waste) : waste;
            found = true;
        }
        if (!found) return -1;
        return (int)(best % MOD);
    }
};
