#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int leastFinishTime(vector<vector<int>>& tires, int changeTime, int numLaps) {
        // After a run's first lap, a lap that costs more than a switch plus the cheapest first lap is never worth running.
        long long cheapest = LLONG_MAX;
        for (auto& tire : tires) cheapest = min(cheapest, (long long)tire[0]);
        long long cap = changeTime + cheapest;
        const long long INF = LLONG_MAX / 4;
        // run[x]: the least time to run x laps in a row on one tire, with no switch.
        vector<long long> run(numLaps + 1, INF);
        for (auto& tire : tires) {
            long long lap = tire[0], total = 0;
            for (int x = 1; x <= numLaps; x++) {
                if (x > 1) {
                    lap *= tire[1];
                    if (lap > cap) break;
                }
                total += lap;
                run[x] = min(run[x], total);
            }
        }
        // best[i]: the least time to finish the first i laps.
        vector<long long> best(numLaps + 1, INF);
        best[0] = 0;
        for (int i = 1; i <= numLaps; i++) {
            for (int last = 1; last <= i; last++) {
                int before = i - last;  // laps finished before the last run
                // Every run after the first starts with a switch.
                long long extra = before > 0 ? changeTime : 0;
                long long time = best[before] + extra + run[last];
                best[i] = min(best[i], time);
            }
        }
        return (int)best[numLaps];
    }
};
