#include <algorithm>
#include <climits>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minSessions(vector<int>& tasks, int sessionTime) {
        int n = tasks.size();
        int full = (1 << n) - 1;
        // best[mask] = (sessions used, hours in the latest one) for the tasks in mask; fewer sessions first.
        vector<pair<int, int>> best(1 << n, {INT_MAX, 0});
        best[0] = {1, 0};
        for (int mask = 0; mask < full; mask++) {
            int sessions = best[mask].first, used = best[mask].second;
            for (int j = 0; j < n; j++) {
                if ((mask >> j) & 1) continue;
                int filled = used + tasks[j];  // the latest session if task j joins it
                pair<int, int> state = {sessions, filled};
                if (filled > sessionTime) state = {sessions + 1, tasks[j]};
                int target = mask | (1 << j);
                best[target] = min(best[target], state);
            }
        }
        return best[full].first;
    }
};
