#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int largestSubmatrix(vector<vector<int>>& matrix) {
        int n = matrix[0].size();
        // heights[j]: how many 1s stack up in column j, ending at the current row.
        vector<int> heights(n, 0);
        int best = 0;
        for (auto& row : matrix) {
            for (int j = 0; j < n; j++) heights[j] = row[j] == 1 ? heights[j] + 1 : 0;
            vector<int> sorted = heights;
            sort(sorted.begin(), sorted.end(), greater<int>());
            for (int rank = 1; rank <= n; rank++) best = max(best, sorted[rank - 1] * rank);
        }
        return best;
    }
};
