#include <cstdlib>
#include <set>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minKnightMoves(int x, int y) {
        vector<pair<int, int>> jumps = {{1, 2}, {2, 1}, {2, -1}, {1, -2}, {-1, -2}, {-2, -1}, {-2, 1}, {-1, 2}};
        // A square and its mirror images take the same number of moves, so abs folds the board onto one quarter.
        pair<int, int> target = {abs(y), abs(x)};
        set<pair<int, int>> newest = {{0, 0}};  // the squares first reached in this round, each a row and a column
        set<pair<int, int>> seen = newest;
        int moves = 0;
        while (!newest.count(target)) {
            moves++;
            set<pair<int, int>> reached;
            for (auto [row, col] : newest) {
                for (auto [dx, dy] : jumps) {
                    pair<int, int> square = {abs(row + dy), abs(col + dx)};
                    if (!seen.count(square)) reached.insert(square);
                }
            }
            newest = reached;
            seen.insert(newest.begin(), newest.end());
        }
        return moves;
    }
};
