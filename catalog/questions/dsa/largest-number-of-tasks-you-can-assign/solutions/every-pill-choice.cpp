#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxTaskAssign(vector<int>& tasks, vector<int>& workers, int pills, int strength) {
        sort(tasks.begin(), tasks.end());
        sort(workers.begin(), workers.end());
        int m = workers.size();

        // No pills left to place: from the weakest worker up, each takes the easiest task left if they can.
        auto countDone = [&](const vector<long long>& line) {
            int nextTask = 0;
            for (long long w : line) {
                if (nextTask < (int)tasks.size() && tasks[nextTask] <= w) nextTask++;
            }
            return nextTask;
        };

        int best = 0;
        for (long long choice = 0; choice < (1LL << m); choice++) {
            // Bit i of choice says whether worker i gets a pill.
            vector<int> chosen;
            for (int i = 0; i < m; i++) {
                if (choice >> i & 1) chosen.push_back(i);
            }
            if ((int)chosen.size() != pills) continue;
            vector<long long> boosted(workers.begin(), workers.end());
            for (int i : chosen) boosted[i] += strength;
            sort(boosted.begin(), boosted.end());
            int done = countDone(boosted);
            best = max(best, done);
        }
        return best;
    }
};
