#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int largestZeroSumSubmatrix(vector<vector<int>>& matrix) {
        int n = matrix.size(), m = matrix[0].size();
        int best = 0;
        for (int top = 0; top < n; top++) {
            vector<int> columnSums(m, 0);
            for (int bottom = top; bottom < n; bottom++) {
                for (int c = 0; c < m; c++) columnSums[c] += matrix[bottom][c];
                int height = bottom - top + 1;
                // Running total -> how many columns were added when it first came up.
                unordered_map<int, int> firstSeen;
                firstSeen[0] = 0;
                int total = 0;
                for (int right = 0; right < m; right++) {
                    total += columnSums[right];
                    int added = right + 1;
                    // emplace stores nothing when the total is already there.
                    int first = firstSeen.emplace(total, added).first->second;
                    int width = added - first;  // 0 when the total is new
                    int area = height * width;
                    best = max(best, area);
                }
            }
        }
        return best;
    }
};
