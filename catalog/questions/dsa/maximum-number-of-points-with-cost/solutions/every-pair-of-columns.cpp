#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxPoints(vector<vector<int>>& points) {
        int n = points[0].size();
        // best[k]: the highest score of a path that ends at column k.
        vector<long long> best(points[0].begin(), points[0].end());
        for (size_t r = 1; r < points.size(); r++) {
            vector<long long> nextBest(n);
            for (int c = 0; c < n; c++) {
                long long carried = best[c];
                for (int k = 0; k < n; k++) {
                    // What the score above column k is worth once it has moved to column c.
                    long long arriving = best[k] - abs(c - k);
                    carried = max(carried, arriving);
                }
                nextBest[c] = points[r][c] + carried;
            }
            best = nextBest;
        }
        return *max_element(best.begin(), best.end());
    }
};
