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
        long long best = LLONG_MAX;
        for (int k = 0; k < n; k++) {
            // Write a[k] twice, then line a up with b, place by place.
            vector<int> lineup(a);
            lineup.insert(lineup.begin() + k, a[k]);
            long long before = 0, after = 0;
            for (int t = 0; t < k; t++) before += abs(lineup[t] - b[t]);
            for (int t = k + 2; t <= n; t++) after += abs(lineup[t] - b[t]);
            // The copied entry and its copy share their walk, so they cost one stretch.
            int source = a[k], small = b[k], large = b[k + 1];
            int spread = max(source, large) - min(source, small);
            long long total = before + spread + after;
            best = min(best, total);
        }
        return best + 1;
    }
};
