#include <vector>
#include <utility>
using namespace std;

class Solution {
public:
    int firstCompleteIndex(vector<int>& arr, vector<vector<int>>& mat) {
        int m = mat.size(), n = mat[0].size();
        vector<pair<int, int>> where(m * n + 1);
        for (int r = 0; r < m; r++)
            for (int c = 0; c < n; c++)
                where[mat[r][c]] = {r, c};
        vector<vector<char>> painted(m, vector<char>(n, 0));
        for (int step = 0; step < (int)arr.size(); step++) {
            auto [r, c] = where[arr[step]];
            painted[r][c] = 1;
            // Only the row and column of the new cell can have just become full: check them.
            if (rowFull(painted, r) || colFull(painted, c)) return step;
        }
        return -1;
    }

private:
    bool rowFull(const vector<vector<char>>& painted, int r) {
        for (char cell : painted[r])
            if (!cell) return false;
        return true;
    }

    bool colFull(const vector<vector<char>>& painted, int c) {
        for (const auto& row : painted)
            if (!row[c]) return false;
        return true;
    }
};
