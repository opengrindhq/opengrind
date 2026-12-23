#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int splitArray(vector<int>& nums, int k) {
        int n = nums.size();
        vector<long long> prefix(n + 1, 0);
        for (int i = 0; i < n; i++) {
            prefix[i + 1] = prefix[i] + nums[i];
        }
        const long long INF = LLONG_MAX;
        // best[i]: smallest largest-part sum for the first i numbers, using the parts counted so far.
        vector<long long> best(n + 1, INF);
        best[0] = 0;
        for (int count = 1; count <= k; count++) {
            // fewer: the same scores with one part fewer.
            vector<long long> fewer = best;
            best.assign(n + 1, INF);
            for (int i = 1; i <= n; i++) {
                // The last part starts at nums[p], after the first p numbers.
                for (int p = 0; p < i; p++) {
                    long long front = fewer[p];
                    long long last = prefix[i] - prefix[p];
                    long long score = max(front, last);
                    best[i] = min(best[i], score);
                }
            }
        }
        return (int)best[n];
    }
};
