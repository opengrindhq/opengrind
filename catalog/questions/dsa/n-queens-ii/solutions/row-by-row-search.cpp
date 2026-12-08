#include <vector>
using namespace std;

class Solution {
public:
    int totalNQueens(int n) {
        vector<bool> cols(n, false);
        vector<bool> slash(2 * n, false);
        vector<bool> back(2 * n, false);
        return place(0, n, cols, slash, back);
    }

private:
    int place(int row, int n, vector<bool>& cols, vector<bool>& slash, vector<bool>& back) {
        if (row == n) return 1;
        int found = 0;
        for (int col = 0; col < n; col++) {
            int up = row + col;
            int down = row - col + n;
            if (cols[col] || slash[up] || back[down]) continue;
            cols[col] = true;
            slash[up] = true;
            back[down] = true;
            found += place(row + 1, n, cols, slash, back);
            cols[col] = false;
            slash[up] = false;
            back[down] = false;
        }
        return found;
    }
};
