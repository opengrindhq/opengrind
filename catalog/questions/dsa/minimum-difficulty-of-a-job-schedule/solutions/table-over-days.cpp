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
        for (int day = 0; day < d; day++) {
            vector<int> next(n + 1, INF);
            for (int i = 1; i <= n; i++) {
                int hardest = 0;
                for (int j = i - 1; j >= 0; j--) {
                    hardest = max(hardest, jobDifficulty[j]);
                    next[i] = min(next[i], best[j] + hardest);
                }
            }
            best = next;
        }
        return best[n];
    }
};
