#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int longestWithinLimit(vector<int>& values, int limit) {
        int n = (int)values.size();
        int lo = 0, hi = n;
        while (lo < hi) {
            int mid = (lo + hi + 1) / 2;
            // What each position costs when mid of them are chosen.
            vector<long long> costs(n);
            for (int i = 0; i < n; i++) {
                costs[i] = (long long)mid * (i + 1) + values[i];
            }
            vector<long long> cheapest = costs;
            sort(cheapest.begin(), cheapest.end());
            cheapest.resize(mid);
            long long total = 0;
            for (long long cost : cheapest) {
                total += cost;
            }
            if (total <= limit) {
                lo = mid;
            } else {
                hi = mid - 1;
            }
        }
        return lo;
    }
};
