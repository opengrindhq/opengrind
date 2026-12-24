#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minDifficulty(vector<int>& jobDifficulty, int d) {
        int n = jobDifficulty.size();
        if (n < d) return -1;
        const int INF = 1000000000;
        // best[i]: lowest total for the first i jobs over the days handled so far.
        vector<int> best(n + 1, INF);
        best[0] = 0;
        for (int day = 1; day <= d; day++) {
            vector<int> fewer = best;  // the same totals with one day fewer
            best.assign(n + 1, INF);
            for (int i = 1; i <= n; i++) {
                // The newest day does jobs p to i - 1. Walk p back, keeping the hardest job seen.
                int hardest = 0;
                for (int p = i - 1; p >= 0; p--) {
                    hardest = max(hardest, jobDifficulty[p]);
                    int total = fewer[p] + hardest;
                    best[i] = min(best[i], total);
                }
            }
        }
        return best[n];
    }
};
