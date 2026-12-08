#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int findMinimumTime(vector<vector<int>>& tasks) {
        sort(tasks.begin(), tasks.end(), [](const vector<int>& a, const vector<int>& b) {
            return a[1] < b[1];
        });
        vector<bool> on(2002, false);
        int total = 0;
        for (const auto& task : tasks) {
            int start = task[0], end = task[1], duration = task[2];
            int running = 0;
            for (int t = start; t <= end; t++) running += on[t];
            int need = duration - running;
            // Later tasks end no sooner, so the latest seconds are the ones they are most likely to share.
            for (int t = end; need > 0; t--) {
                if (!on[t]) {
                    on[t] = true;
                    total++;
                    need--;
                }
            }
        }
        return total;
    }
};
