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
            int largest = sizes.back();
            if (largest < packages.back()) continue;  // the largest package doesn't fit this supplier
            long long waste = 0;
            int start = 0;  // packages before this index already have a box
            for (int box : sizes) {
                // Packages above the last size and up to this one take this box, the smallest that fits them.
                int end = upper_bound(packages.begin(), packages.end(), box) - packages.begin();
                int count = end - start;
                long long room = (long long)box * count;
                long long packed = prefix[end] - prefix[start];
                long long gap = room - packed;
                waste += gap;
                start = end;
            }
            best = found ? min(best, waste) : waste;
            found = true;
        }
        if (!found) return -1;
        return (int)(best % MOD);
    }
};
