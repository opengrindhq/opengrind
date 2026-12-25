#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long mostPoints(vector<vector<int>>& questions) {
        int n = questions.size();
        // best[i] is the most points that can still be earned from question i onward.
        vector<long long> best(n + 1, 0);
        for (int i = n - 1; i >= 0; --i) {
            long long points = questions[i][0];
            int brainpower = questions[i][1];
            long long skip = best[i + 1];
            // Solving question i blocks the next brainpower questions, so land is the first one still open.
            int land = min(n, i + brainpower + 1);
            long long rest = best[land];
            long long solve = points + rest;
            best[i] = max(skip, solve);
        }
        return best[0];
    }
};
