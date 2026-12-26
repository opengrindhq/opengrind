#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countOccurrences(vector<vector<char>>& matrix, string word) {
        int rows = matrix.size(), cols = matrix[0].size();
        vector<vector<bool>> seen(rows, vector<bool>(cols, false));
        int count = 0;
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
                if (matrix[r][c] == word[0]) {
                    int ways = walk(matrix, seen, word, r, c, 1);
                    count += ways;
                }
        return count;
    }

private:
    int walk(vector<vector<char>>& matrix, vector<vector<bool>>& seen, const string& word, int r, int c, int k) {
        if (k == (int)word.size()) return 1;
        int rows = matrix.size(), cols = matrix[0].size();
        char wanted = word[k];
        int total = 0;
        seen[r][c] = true;
        for (int dr = -1; dr <= 1; dr++)
            for (int dc = -1; dc <= 1; dc++) {
                if (dr == 0 && dc == 0) continue;
                int nr = r + dr, nc = c + dc;
                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols) continue;
                if (seen[nr][nc] || matrix[nr][nc] != wanted) continue;
                total += walk(matrix, seen, word, nr, nc, k + 1);
            }
        seen[r][c] = false;
        return total;
    }
};
