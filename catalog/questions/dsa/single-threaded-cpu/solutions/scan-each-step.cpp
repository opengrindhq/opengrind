#include <algorithm>
#include <climits>
#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> getOrder(vector<vector<int>>& tasks) {
        int n = tasks.size();
        set<int> pending;
        for (int i = 0; i < n; i++) pending.insert(i);
        vector<int> result;
        long long clock = 0;
        while (!pending.empty()) {
            vector<int> ready;
            int nextRelease = INT_MAX;
            for (int i : pending) {
                if (tasks[i][0] <= clock) ready.push_back(i);
                nextRelease = min(nextRelease, tasks[i][0]);
            }
            if (ready.empty()) {
                // Nobody is waiting: jump to the next release.
                clock = nextRelease;
                continue;
            }
            // ready runs from the lowest number up, so a tie keeps the earlier one.
            int best = ready[0];
            for (int i : ready) {
                if (tasks[i][1] < tasks[best][1]) best = i;
            }
            pending.erase(best);
            result.push_back(best);
            clock += tasks[best][1];
        }
        return result;
    }
};
