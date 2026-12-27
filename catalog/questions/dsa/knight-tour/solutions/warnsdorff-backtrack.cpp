#include <algorithm>
#include <tuple>
#include <utility>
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
    // The squares one jump from (r, c) that hold no label yet.
    static vector<pair<int, int>> unused(const vector<vector<int>>& board, int n, int m, int r, int c) {
        vector<pair<int, int>> squares;
        for (int k = 0; k < 8; k++) {
            int nr = r + DR[k], nc = c + DC[k];
            if (nr >= 0 && nr < n && nc >= 0 && nc < m && board[nr][nc] == 0) squares.push_back({nr, nc});
        }
        return squares;
    }

    static bool extend(vector<vector<int>>& board, int n, int m, int r, int c, int step) {
        int total = n * m;
        if (step > total) return true;
        vector<tuple<int, int, int>> options;
        for (auto [nr, nc] : unused(board, n, m, r, c))
            options.push_back({(int)unused(board, n, m, nr, nc).size(), nr, nc});
        sort(options.begin(), options.end());
        for (auto [ways, nr, nc] : options) {
            board[nr][nc] = step;
            if (extend(board, n, m, nr, nc, step + 1)) return true;
            board[nr][nc] = 0;
        }
        return false;
    }
};
