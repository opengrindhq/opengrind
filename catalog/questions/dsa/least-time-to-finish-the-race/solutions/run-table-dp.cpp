#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int leastFinishTime(vector<vector<int>>& tires, int changeTime, int numLaps) {
        // A lap after the first of a run that costs more than a change plus the cheapest first lap is never worth running.
        long long cap = LLONG_MAX;
        for (auto& tire : tires) cap = min(cap, (long long)tire[0]);
        cap += changeTime;
        const long long INF = LLONG_MAX / 4;
        // run[x]: the least time to run x laps in a row on one tire, with no change.
        vector<long long> run(numLaps + 1, INF);
        for (auto& tire : tires) {
            long long lap = tire[0], total = 0;
            for (int x = 1; x <= numLaps; x++) {
                if (x > 1 && lap > cap) break;
                total += lap;
                run[x] = min(run[x], total);
                lap *= tire[1];
            }
        }
        // best[i]: the least time to finish the first i laps, ending a run exactly there.
        vector<long long> best(numLaps + 1, INF);
        best[0] = 0;
        for (int i = 1; i <= numLaps; i++) {
            for (int x = 1; x <= i; x++) {
                // Every run after the first starts with a change.
                long long extra = (i > x) ? changeTime : 0;
                best[i] = min(best[i], best[i - x] + extra + run[x]);
            }
        }
        return (int)best[numLaps];
    }
};
