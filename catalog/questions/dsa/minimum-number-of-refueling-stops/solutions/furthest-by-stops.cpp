#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minRefuelStops(int target, int startFuel, vector<vector<int>>& stations) {
        // reach[j] is the furthest mile the car can get to with j stops, using only the stations looked at so far.
        int n = stations.size();
        vector<long long> reach(n + 1, 0);
        reach[0] = startFuel;
        for (int i = 0; i < n; i++) {
            int pos = stations[i][0], amount = stations[i][1];
            // Walk the counts downwards, so a station is never used twice in the same pass.
            for (int j = i; j >= 0; j--) {
                int more = j + 1;  // the count if the car stops here too
                if (reach[j] >= pos) {
                    long long further = reach[j] + amount;
                    reach[more] = max(reach[more], further);
                }
            }
        }
        for (int stops = 0; stops <= n; stops++) {
            if (reach[stops] >= target) return stops;
        }
        return -1;
    }
};
