#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int minTotalDistance(vector<vector<int>>& workers, vector<vector<int>>& bikes) {
        int n = workers.size(), m = bikes.size();
        // best[mask] is the least total for giving the first popcount(mask) workers exactly the bikes in mask.
        // -1 marks a mask that no assignment reaches.
        vector<int> best(1 << m, -1);
        best[0] = 0;
        int answer = -1;
        for (int mask = 0; mask < (1 << m); mask++) {
            if (best[mask] < 0) continue;
            int k = 0;
            for (int j = 0; j < m; j++) {
                if (mask >> j & 1) k++;
            }
            if (k == n) {
                if (answer < 0 || best[mask] < answer) answer = best[mask];
                continue;
            }
            int wx = workers[k][0], wy = workers[k][1];
            for (int j = 0; j < m; j++) {
                if (mask >> j & 1) continue;
                int distance = abs(wx - bikes[j][0]) + abs(wy - bikes[j][1]);
                int cost = best[mask] + distance;
                int nxt = mask | (1 << j);
                int kept = best[nxt] < 0 ? cost : min(best[nxt], cost);
                best[nxt] = kept;
            }
        }
        return answer;
    }
};
