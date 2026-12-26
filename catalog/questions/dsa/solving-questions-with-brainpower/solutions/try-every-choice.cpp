#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long mostPoints(vector<vector<int>>& questions) {
        return bestFrom(questions, 0);
    }

private:
    // The most points that can still be earned from question i onward.
    long long bestFrom(const vector<vector<int>>& questions, int i) {
        int n = questions.size();
        if (i >= n) return 0;
        long long points = questions[i][0];
        int brainpower = questions[i][1];
        long long skip = bestFrom(questions, i + 1);
        // Solving question i blocks the next brainpower questions, so land is the first one still open.
        int land = i + brainpower + 1;
        long long rest = bestFrom(questions, land);
        long long solve = points + rest;
        long long best = max(skip, solve);
        return best;
    }
};
