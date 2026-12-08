#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long minimumRemoval(vector<int>& beans) {
        vector<int> sorted = beans;
        sort(sorted.begin(), sorted.end());
        long long total = 0;
        for (int b : sorted) total += b;
        long long n = sorted.size(), best = total;
        for (long long i = 0; i < n; i++) {
            best = min(best, total - (n - i) * sorted[i]);
        }
        return best;
    }
};
