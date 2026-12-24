#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int superEggDrop(int k, int n) {
        const int INF = 1000000000;
        // worst[e][f]: fewest drops that always settle f floors with e eggs
        vector<vector<int>> worst(k + 1, vector<int>(n + 1, INF));
        for (int e = 0; e <= k; e++) worst[e][0] = 0;
        for (int e = 1; e <= k; e++) {
            for (int f = 1; f <= n; f++) {
                int best = INF;
                // Drop from floor x: x - 1 floors are left if the egg breaks, f - x if it survives.
                for (int x = 1; x <= f; x++) {
                    int ifBreaks = worst[e - 1][x - 1];
                    int ifSurvives = worst[e][f - x];
                    int worse = max(ifBreaks, ifSurvives);
                    best = min(best, worse);
                }
                worst[e][f] = best + 1;
            }
        }
        return worst[k][n];
    }
};
