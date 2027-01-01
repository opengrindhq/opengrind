class Solution {
public:
    bool checkXMatrix(vector<vector<int>>& grid) {
        int n = grid.size();
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                int value = grid[i][j];
                bool onFirst = i == j;
                bool onSecond = i + j == n - 1;
                bool onDiagonal = onFirst || onSecond;
                if (onDiagonal && value == 0) return false;
                if (!onDiagonal && value != 0) return false;
            }
        }
        return true;
    }
};
