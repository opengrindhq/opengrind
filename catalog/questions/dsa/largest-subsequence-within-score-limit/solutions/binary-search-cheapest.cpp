#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int longestWithinLimit(vector<int>& values, int limit) {
        int lo = 0, hi = (int)values.size();
        while (lo < hi) {
            int mid = (lo + hi + 1) / 2;
            if (minScore(values, mid) <= limit) {
                lo = mid;
            } else {
                hi = mid - 1;
            }
        }
        return lo;
    }

private:
    long long minScore(vector<int>& values, int k) {
        int n = (int)values.size();
        vector<long long> costs(n);
        for (int i = 0; i < n; i++) {
            costs[i] = (long long)k * (i + 1) + values[i];
        }
        sort(costs.begin(), costs.end());
        long long total = 0;
        for (int i = 0; i < k; i++) {
            total += costs[i];
        }
        return total;
    }
};
