#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    static constexpr int INF = 1000000000;

    // Lowest total for the jobs from start to the end, using exactly `days` days.
    int cheapest(const vector<int>& jobDifficulty, int start, int days) {
        int n = jobDifficulty.size();
        if (start == n || days == 0) return start == n && days == 0 ? 0 : INF;
        int best = INF;
        int hardest = 0;
        for (int end = start; end < n; end++) {
            // Today does jobs start to end. Later days do the rest.
            hardest = max(hardest, jobDifficulty[end]);
            best = min(best, hardest + cheapest(jobDifficulty, end + 1, days - 1));
        }
        return best;
    }

public:
    int minDifficulty(vector<int>& jobDifficulty, int d) {
        int n = jobDifficulty.size();
        if (n < d) return -1;
        return cheapest(jobDifficulty, 0, d);
    }
};
