#include <algorithm>
#include <climits>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minLength(string s, int numOps) {
        int n = s.size();
        // mismatch[p][x] counts the characters among the first x that differ from p.
        vector<vector<int>> mismatch(2, vector<int>(n + 1, 0));
        for (int x = 0; x < n; x++) {
            mismatch[0][x + 1] = mismatch[0][x] + (s[x] == '1');
            mismatch[1][x + 1] = mismatch[1][x] + (s[x] == '0');
        }
        auto fewestFlips = [&](int limit) {
            // score[p][j] is the best cost for the first j characters, ending in a piece of 1 - p, minus mismatch[p][j].
            vector<vector<int>> score(2, vector<int>(n + 1, 0));
            int cost[2] = {0, 0};
            for (int x = 1; x <= n; x++) {
                int lo = max(0, x - limit);
                int best[2];
                for (int p = 0; p < 2; p++) {
                    best[p] = INT_MAX;
                    for (int j = lo; j < x; j++) {
                        best[p] = min(best[p], score[p][j]);
                    }
                    cost[p] = best[p] + mismatch[p][x];
                }
                score[0][x] = cost[1] - mismatch[0][x];
                score[1][x] = cost[0] - mismatch[1][x];
            }
            return min(cost[0], cost[1]);
        };
        int lo = 1, hi = n;
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            if (fewestFlips(mid) <= numOps) {
                hi = mid;
            } else {
                lo = mid + 1;
            }
        }
        return lo;
    }
};
