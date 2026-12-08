#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minSpaceWastedKResizing(vector<int>& nums, int k) {
        int n = nums.size();
        vector<long long> prefix(n + 1, 0);
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];
        vector<vector<long long>> cost(n + 1, vector<long long>(n + 1, 0));
        for (int s = 0; s < n; s++) {
            long long largest = 0;
            for (int e = s + 1; e <= n; e++) {
                largest = max(largest, (long long)nums[e - 1]);
                cost[s][e] = largest * (e - s) - (prefix[e] - prefix[s]);
            }
        }
        const long long INF = 1000000000000000000LL;
        vector<long long> best(n + 1, INF);
        best[0] = 0;
        for (int round = 0; round < min(k + 1, n); round++) {
            vector<long long> next = best;
            for (int e = 1; e <= n; e++) {
                for (int s = 0; s < e; s++) {
                    next[e] = min(next[e], best[s] + cost[s][e]);
                }
            }
            best = next;
        }
        return (int)best[n];
    }
};
