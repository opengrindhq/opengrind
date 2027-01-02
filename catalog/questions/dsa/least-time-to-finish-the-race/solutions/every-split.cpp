#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int leastFinishTime(vector<vector<int>>& tires, int changeTime, int numLaps) {
        const long long LIMIT = 1000000000;  // more than any answer: 1,000 first laps and 999 switches come to less than 200 million
        const long long INF = LLONG_MAX / 4;
        // run[x]: the least time to run x laps in a row on one tire, with no switch.
        vector<long long> run(numLaps + 1, INF);
        for (auto& tire : tires) {
            long long lap = tire[0], total = 0;
            for (int x = 1; x <= numLaps; x++) {
                total += lap;
                if (total > LIMIT) break;
                run[x] = min(run[x], total);
                lap *= tire[1];
            }
        }
        long long answer = finish(run, changeTime, numLaps);
        return (int)answer;
    }

private:
    // The least time to finish the first `laps` laps, trying every length for the last run.
    long long finish(const vector<long long>& run, int changeTime, int laps) {
        if (laps == 0) return 0;
        long long best = LLONG_MAX;
        for (int last = 1; last <= laps; last++) {
            int before = laps - last;  // laps finished before the last run
            long long earlier = finish(run, changeTime, before);
            // A switch is paid only when something came before the last run.
            long long extra = before > 0 ? changeTime : 0;
            long long time = earlier + extra + run[last];
            best = min(best, time);
        }
        return best;
    }
};
