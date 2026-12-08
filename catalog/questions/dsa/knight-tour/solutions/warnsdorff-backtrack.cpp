#include <algorithm>
#include <tuple>
#include <vector>
using namespace std;

const int DR[8] = {1, 2, 2, 1, -1, -2, -2, -1};
const int DC[8] = {2, 1, -1, -2, -2, -1, 1, 2};

class Solution {
public:
    vector<vector<int>> knightTour(int n, int m) {
        vector<vector<int>> board(n, vector<int>(m, 0));
        board[0][0] = 1;
        if (extend(board, n, m, 0, 0, 2)) return board;
        return vector<vector<int>>(n, vector<int>(m, -1));
    }

private:
    static bool isFree(const vector<vector<int>>& board, int n, int m, int r, int c) {
        return r >= 0 && r < n && c >= 0 && c < m && board[r][c] == 0;
    }

    static int openMoves(const vector<vector<int>>& board, int n, int m, int r, int c) {
        int count = 0;
        for (int k = 0; k < 8; k++)
            if (isFree(board, n, m, r + DR[k], c + DC[k])) count++;
        return count;
    }

    static bool extend(vector<vector<int>>& board, int n, int m, int r, int c, int step) {
        if (step > n * m) return true;
        vector<tuple<int, int, int>> options;
        for (int k = 0; k < 8; k++) {
            int nr = r + DR[k], nc = c + DC[k];
            if (isFree(board, n, m, nr, nc))
                options.push_back(make_tuple(openMoves(board, n, m, nr, nc), nr, nc));
        }
        sort(options.begin(), options.end());
        for (const auto& opt : options) {
            int nr = get<1>(opt), nc = get<2>(opt);
            board[nr][nc] = step;
            if (extend(board, n, m, nr, nc, step + 1)) return true;
            board[nr][nc] = 0;
        }
        return false;
    }
};
