#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minSpaceWastedKResizing(vector<int>& nums, int k) {
        int n = nums.size();
        vector<long long> prefix(n + 1, 0);
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];
        // cost[s][e]: waste when the times s to e - 1 share one size, the largest need among them.
        vector<vector<long long>> cost(n + 1, vector<long long>(n + 1, 0));
        for (int s = 0; s < n; s++) {
            long long largest = 0;
            for (int e = s + 1; e <= n; e++) {
                largest = max(largest, (long long)nums[e - 1]);
                cost[s][e] = largest * (e - s) - (prefix[e] - prefix[s]);
            }
        }
        const long long INF = 1000000000000000000LL;
        // best[e]: least waste for the first e times, with one resize fewer than this row allows.
        vector<long long> best(n + 1, INF);
        best[0] = 0;
        for (int resizes = 0; resizes < min(k + 1, n); resizes++) {
            vector<long long> row(n + 1, 0);
            for (int e = 1; e <= n; e++) {
                // The last stretch runs from time s to time e - 1. Try every start, and keep the best as cut.
                vector<long long> totals(e, INF);
                int cut = 0;
                for (int s = 0; s < e; s++) {
                    if (best[s] < INF) totals[s] = best[s] + cost[s][e];
                    if (totals[s] < totals[cut]) cut = s;
                }
                row[e] = totals[cut];
            }
            best = row;
        }
        return (int)best[n];
    }
};
