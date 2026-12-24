#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int jobScheduling(vector<int>& startTime, vector<int>& endTime, vector<int>& profit) {
        int n = startTime.size();
        vector<int> order(n);
        iota(order.begin(), order.end(), 0);
        sort(order.begin(), order.end(), [&](int a, int b) { return endTime[a] < endTime[b]; });
        vector<int> ends(n);
        for (int i = 0; i < n; i++) ends[i] = endTime[order[i]];

        vector<int> best(n + 1, 0);  // best[i]: most profit from the first i jobs in end order
        for (int i = 1; i <= n; i++) {
            int start = startTime[order[i - 1]], gain = profit[order[i - 1]];
            // jobs ending by this job's start are a prefix of the end order, all before this job
            int k = upper_bound(ends.begin(), ends.begin() + (i - 1), start) - ends.begin();
            int take = best[k] + gain;
            int skip = best[i - 1];
            best[i] = max(take, skip);
        }
        return best[n];
    }
};
