#include <utility>
#include <vector>
using namespace std;

class Solution {
    // Bit d (1 to 9) is set when digit d is already used in that row, column or box.
    int rows[9], cols[9], boxes[9];
    vector<vector<char>>* grid;

    int options(int r, int c) const {
        return 0x3FE & ~(rows[r] | cols[c] | boxes[3 * (r / 3) + c / 3]);
    }

    bool fill(vector<pair<int, int>>& left) {
        if (left.empty()) return true;
        // The blank with the fewest digits left is the most constrained one: try it first.
        size_t best = 0;
        int fewest = 10;
        for (size_t i = 0; i < left.size(); i++) {
            int n = __builtin_popcount(options(left[i].first, left[i].second));
            if (n < fewest) {
                fewest = n;
                best = i;
            }
        }
        swap(left[best], left.back());
        int r = left.back().first, c = left.back().second;
        left.pop_back();
        int mask = options(r, c);
        int b = 3 * (r / 3) + c / 3;
        for (int d = 1; d <= 9; d++) {
            int bit = 1 << d;
            if (mask & bit) {
                (*grid)[r][c] = char('0' + d);
                rows[r] |= bit;
                cols[c] |= bit;
                boxes[b] |= bit;
                if (fill(left)) return true;
                rows[r] ^= bit;
                cols[c] ^= bit;
                boxes[b] ^= bit;
            }
        }
        (*grid)[r][c] = '.';
        left.push_back({r, c});
        return false;
    }

public:
    void solveSudoku(vector<vector<char>>& board) {
        grid = &board;
        for (int i = 0; i < 9; i++) rows[i] = cols[i] = boxes[i] = 0;
        vector<pair<int, int>> todo;
        for (int r = 0; r < 9; r++)
            for (int c = 0; c < 9; c++) {
                if (board[r][c] == '.') {
                    todo.push_back({r, c});
                } else {
                    int bit = 1 << (board[r][c] - '0');
                    rows[r] |= bit;
                    cols[c] |= bit;
                    boxes[3 * (r / 3) + c / 3] |= bit;
                }
            }
        fill(todo);
    }
};
