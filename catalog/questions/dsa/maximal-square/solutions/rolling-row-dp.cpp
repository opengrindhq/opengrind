#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maximalSquare(vector<vector<char>>& matrix) {
        int rows = (int)matrix.size();
        int cols = (int)matrix[0].size();
        vector<int> previous(cols + 1, 0);
        int best = 0;
        for (int r = 0; r < rows; r++) {
            vector<int> current(cols + 1, 0);
            for (int c = 0; c < cols; c++) {
                int side = 0;
                if (matrix[r][c] == '1') {
                    int above = previous[c + 1];
                    int left = current[c];
                    int diagonal = previous[c];
                    int smallest = min({above, left, diagonal});
                    side = smallest + 1;
                }
                current[c + 1] = side;
                best = max(best, side);
            }
            previous = current;
        }
        return best * best;
    }
};
