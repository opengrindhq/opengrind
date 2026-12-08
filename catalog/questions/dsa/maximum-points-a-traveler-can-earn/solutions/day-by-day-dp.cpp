#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxScore(int n, int k, vector<vector<int>>& stayScore, vector<vector<int>>& travelScore) {
        // best[c]: most points so far, with the traveler in city c at the start of the next day.
        vector<long long> best(n, 0), next(n);
        for (int i = 0; i < k; i++) {
            for (int c = 0; c < n; c++) {
                // Arriving in c: the best total from any city plus the move. A move to the same city is worth 0,
                // so it never beats staying and can stay in the loop.
                long long arrive = 0;
                bool first = true;
                for (int p = 0; p < n; p++) {
                    long long value = best[p] + travelScore[p][c];
                    if (first || value > arrive) {
                        arrive = value;
                        first = false;
                    }
                }
                next[c] = max(arrive, best[c] + stayScore[i][c]);
            }
            best = next;
        }
        return (int)*max_element(best.begin(), best.end());
    }
};
