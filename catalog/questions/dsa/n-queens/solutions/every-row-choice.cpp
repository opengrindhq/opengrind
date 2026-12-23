#include <cstdlib>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<string>> solveNQueens(int n) {
        vector<vector<string>> boards;
        vector<int> columns(n, 0);  // columns[row] is that row's queen
        while (true) {
            if (!clashes(columns, n)) {
                vector<string> board;
                for (int c : columns) {
                    string line(n, '.');
                    line[c] = 'Q';
                    board.push_back(line);
                }
                boards.push_back(board);
            }
            // The next combination: count up, with the last row turning fastest.
            int row = n - 1;
            while (row >= 0 && columns[row] == n - 1) columns[row--] = 0;
            if (row < 0) return boards;
            columns[row]++;
        }
    }

private:
    bool clashes(const vector<int>& columns, int n) {
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                int apart = abs(columns[i] - columns[j]);
                if (apart == 0 || apart == j - i) return true;
            }
        }
        return false;
    }
};
