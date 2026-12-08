class Solution {
public:
    bool checkXMatrix(vector<vector<int>>& grid) {
        int n = grid.size();
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                bool onDiagonal = i == j || i + j == n - 1;
                if (onDiagonal && grid[i][j] == 0) return false;
                if (!onDiagonal && grid[i][j] != 0) return false;
            }
        }
        return true;
    }
};
