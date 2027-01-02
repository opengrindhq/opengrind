#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxEqualLength(vector<int>& a, int x) {
        int n = a.size(), best = 0;
        for (int left = 0; left < n; left++) {
            long long high = 0, total = 0;
            int size = 0;  // the longest run from this start that fits the budget
            for (int right = left; right < n; right++) {
                high = max(high, (long long)a[right]);
                total += a[right];
                long long cost = (right - left + 1) * high - total;
                if (cost > x) break;  // a longer run never costs less
                size = right - left + 1;
            }
            best = max(best, size);
        }
        return best;
    }
};
