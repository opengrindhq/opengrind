#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long minimumRemoval(vector<int>& beans) {
        vector<int> sizes = beans;
        sort(sizes.begin(), sizes.end());
        long long total = 0;
        for (int b : sizes) total += b;
        int n = sizes.size();
        long long best = total;
        for (int i = 0; i < n; i++) {
            int size = sizes[i];
            // Bags before index i are emptied; bags from index i onward are trimmed down to size.
            long long count = n - i;
            long long kept = count * size;
            long long cost = total - kept;
            best = min(best, cost);
        }
        return best;
    }
};
