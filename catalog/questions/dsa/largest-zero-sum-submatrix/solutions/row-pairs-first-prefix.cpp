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
                unordered_map<int, int> firstSeen;
                firstSeen[0] = 0;
                int total = 0;
                for (int j = 0; j < m; j++) {
                    total += columnSums[j];
                    auto it = firstSeen.find(total);
                    if (it != firstSeen.end()) {
                        best = max(best, height * (j + 1 - it->second));
                    } else {
                        firstSeen[total] = j + 1;
                    }
                }
            }
        }
        return best;
    }
};
