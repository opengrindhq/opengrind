#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    // fromLeft[c]: the most that can arrive in column c from itself or any column to its left.
    vector<long long> sweepFromLeft(const vector<long long>& best) {
        int n = best.size();
        vector<long long> fromLeft = best;
        for (int c = 1; c < n; c++) {
            long long arriving = fromLeft[c - 1] - 1;  // one more column sideways, one point less
            fromLeft[c] = max(best[c], arriving);
        }
        return fromLeft;
    }

    // fromRight[c]: the same, from itself or any column to its right.
    vector<long long> sweepFromRight(const vector<long long>& best) {
        int n = best.size();
        vector<long long> fromRight = best;
        for (int c = n - 2; c >= 0; c--) {
            long long arriving = fromRight[c + 1] - 1;
            fromRight[c] = max(best[c], arriving);
        }
        return fromRight;
    }

public:
    long long maxPoints(vector<vector<int>>& points) {
        int n = points[0].size();
        // best[c]: the highest score of a path that ends at column c.
        vector<long long> best(points[0].begin(), points[0].end());
        for (size_t r = 1; r < points.size(); r++) {
            vector<long long> left = sweepFromLeft(best);
            vector<long long> right = sweepFromRight(best);
            vector<long long> nextBest(n);
            for (int c = 0; c < n; c++) {
                long long carried = max(left[c], right[c]);
                nextBest[c] = points[r][c] + carried;
            }
            best = nextBest;
        }
        return *max_element(best.begin(), best.end());
    }
};
