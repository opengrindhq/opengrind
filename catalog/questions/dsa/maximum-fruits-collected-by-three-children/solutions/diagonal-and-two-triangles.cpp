#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxCollectedFruits(vector<vector<int>>& fruits) {
        int n = (int)fruits.size();
        long long diagonal = 0;
        for (int i = 0; i < n; i++) diagonal += fruits[i][i];
        long long above = bestAboveDiagonal(fruits);
        vector<vector<int>> transposed(n, vector<int>(n));
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++) transposed[j][i] = fruits[i][j];
        long long below = bestAboveDiagonal(transposed);
        long long total = diagonal + above + below;
        return (int)total;
    }

private:
    long long bestAboveDiagonal(const vector<vector<int>>& grid) {
        int n = (int)grid.size();
        const long long unreachable = -1;
        vector<long long> best(n, unreachable), current(n, unreachable);
        best[n - 1] = grid[0][n - 1];
        for (int row = 1; row < n - 1; row++) {
            fill(current.begin(), current.end(), unreachable);
            for (int col = row + 1; col < n; col++) {
                long long reach = best[col - 1];
                reach = max(reach, best[col]);
                if (col + 1 < n) reach = max(reach, best[col + 1]);
                long long collected = reach >= 0 ? reach + grid[row][col] : unreachable;
                current[col] = collected;
            }
            swap(best, current);
        }
        return best[n - 1];
    }
};
