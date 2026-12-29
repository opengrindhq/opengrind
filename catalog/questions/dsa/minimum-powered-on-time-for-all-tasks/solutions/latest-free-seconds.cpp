#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int findMinimumTime(vector<vector<int>>& tasks) {
        vector<vector<int>> byEnd = tasks;
        sort(byEnd.begin(), byEnd.end(), [](const vector<int>& a, const vector<int>& b) {
            return a[1] < b[1];
        });
        int lastSecond = byEnd.back()[1];
        // on[t] is true when the computer is on during second t.
        vector<bool> on(lastSecond + 1, false);
        int total = 0;
        for (const auto& task : byEnd) {
            int start = task[0], end = task[1], duration = task[2];
            int running = 0;
            for (int t = start; t <= end; t++) running += on[t];
            int need = max(0, duration - running);
            // Later tasks end no sooner, so the latest seconds are the ones they are most likely to share.
            int added = 0;
            for (int t = end; added < need; t--) {
                if (!on[t]) {
                    on[t] = true;
                    added++;
                }
            }
            total += added;
        }
        return total;
    }
};
