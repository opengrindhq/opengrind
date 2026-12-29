#include <vector>
using namespace std;

class Solution {
public:
    int minSwaps(vector<vector<int>>& grid) {
        int n = grid.size();
        // zeros[r]: how many zeros row r ends with.
        vector<int> zeros(n, 0);
        for (int r = 0; r < n; r++) {
            int count = 0;
            while (count < n && grid[r][n - 1 - count] == 0) count++;
            zeros[r] = count;
        }
        int swaps = 0;
        for (int i = 0; i < n; i++) {
            int need = n - 1 - i;
            int j = i;
            while (j < n && zeros[j] < need) j++;
            if (j == n) return -1;
            // Move the row up one neighbour at a time; each move is one swap, and the rows it passes shift down.
            int moves = j - i;
            swaps += moves;
            int row = zeros[j];
            zeros.erase(zeros.begin() + j);
            zeros.insert(zeros.begin() + i, row);
        }
        return swaps;
    }
};
