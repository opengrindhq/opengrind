#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minSessions(vector<int>& tasks, int sessionTime) {
        int n = tasks.size();
        int full = (1 << n) - 1;
        const pair<int, int> none = {-1, -1};
        // best[mask] = (sessions used, hours in the latest one) for the tasks in mask; fewer sessions first.
        vector<pair<int, int>> best(1 << n, none);
        best[0] = {1, 0};
        for (int mask = 0; mask <= full; mask++) {
            if (best[mask] == none) continue;
            int sessions = best[mask].first, used = best[mask].second;
            for (int j = 0; j < n; j++) {
                if ((mask >> j) & 1) continue;
                pair<int, int> next = used + tasks[j] <= sessionTime
                    ? make_pair(sessions, used + tasks[j])
                    : make_pair(sessions + 1, tasks[j]);
                int target = mask | (1 << j);
                if (best[target] == none || next < best[target]) best[target] = next;
            }
        }
        return best[full].first;
    }
};
