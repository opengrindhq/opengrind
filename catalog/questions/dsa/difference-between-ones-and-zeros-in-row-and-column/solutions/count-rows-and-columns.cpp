#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> onesMinusZeros(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        // First pass: count the ones in every row and every column, once.
        vector<int> rowOnes(m, 0), colOnes(n, 0);
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                rowOnes[r] += grid[r][c];
                colOnes[c] += grid[r][c];
            }
        }
        // Second pass: a line's part is its ones minus its zeros. A row has n cells, a column has m.
        vector<vector<int>> diff(m, vector<int>(n, 0));
        for (int r = 0; r < m; r++) {
            int rowZeros = n - rowOnes[r];
            int rowPart = rowOnes[r] - rowZeros;
            for (int c = 0; c < n; c++) {
                int colZeros = m - colOnes[c];
                int colPart = colOnes[c] - colZeros;
                diff[r][c] = rowPart + colPart;
            }
        }
        return diff;
    }
};
