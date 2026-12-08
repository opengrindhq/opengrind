#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
    // totals[i]: the largest sum of a row that never drops up to position i, with each tower under its limit.
    static vector<long long> risingTotals(const vector<int>& heights) {
        int n = heights.size();
        vector<long long> totals(n);
        vector<pair<long long, long long>> stack;  // (height, towers covered), tallest on top
        long long total = 0;
        for (int i = 0; i < n; i++) {
            long long h = heights[i], covered = 1;
            // Towers that stand taller than the new limit must come down to it.
            while (!stack.empty() && stack.back().first >= h) {
                total -= stack.back().first * stack.back().second;
                covered += stack.back().second;
                stack.pop_back();
            }
            stack.push_back({h, covered});
            total += h * covered;
            totals[i] = total;
        }
        return totals;
    }

public:
    long long maxMountainSum(vector<int>& maxHeights) {
        int n = maxHeights.size();
        vector<long long> left = risingTotals(maxHeights);
        vector<int> reversed(maxHeights.rbegin(), maxHeights.rend());
        vector<long long> right = risingTotals(reversed);
        long long best = 0;
        for (int i = 0; i < n; i++) {
            best = max(best, left[i] + right[n - 1 - i] - maxHeights[i]);
        }
        return best;
    }
};
