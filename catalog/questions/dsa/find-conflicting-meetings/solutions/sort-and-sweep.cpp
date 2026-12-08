#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findConflictingMeetings(vector<vector<int>>& meetings) {
        int n = meetings.size();
        vector<int> order(n);
        for (int i = 0; i < n; i++) order[i] = i;
        sort(order.begin(), order.end(), [&](int a, int b) { return meetings[a][0] < meetings[b][0]; });
        vector<int> ans(n, -1);
        int best = -1;
        for (int p = 0; p < n; p++) {
            int i = order[p];
            int s = meetings[i][0], e = meetings[i][1];
            if (best != -1 && meetings[best][1] > s) ans[i] = best;
            if (best == -1 || e > meetings[best][1]) best = i;
            if (ans[i] == -1 && p + 1 < n && meetings[order[p + 1]][0] < e) ans[i] = order[p + 1];
        }
        return ans;
    }
};
