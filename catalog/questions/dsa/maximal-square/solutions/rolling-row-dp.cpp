#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int maximalSquare(vector<vector<char>>& matrix) {
        int rows = (int)matrix.size();
        int cols = (int)matrix[0].size();
        vector<int> previous(cols + 1, 0), current(cols + 1, 0);
        int best = 0;
        for (int r = 0; r < rows; r++) {
            fill(current.begin(), current.end(), 0);
            for (int c = 0; c < cols; c++) {
                if (matrix[r][c] == '1') {
                    current[c + 1] = min({previous[c], previous[c + 1], current[c]}) + 1;
                    best = max(best, current[c + 1]);
                }
            }
            swap(previous, current);
        }
        return best * best;
    }
};
