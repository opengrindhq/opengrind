#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

typedef vector<pair<int, int>> Shape;

// Each cell is (rows up, columns right) from the piece's bottom left corner.
static Shape baseShape(char piece) {
    switch (piece) {
        case 'I': return {{0, 0}, {0, 1}, {0, 2}, {0, 3}};
        case 'O': return {{0, 0}, {0, 1}, {1, 0}, {1, 1}};
        case 'T': return {{0, 0}, {0, 1}, {0, 2}, {1, 1}};
        case 'L': return {{0, 0}, {0, 1}, {0, 2}, {1, 2}};
        case 'J': return {{0, 0}, {0, 1}, {0, 2}, {1, 0}};
        case 'S': return {{0, 0}, {0, 1}, {1, 1}, {1, 2}};
        default: return {{0, 1}, {0, 2}, {1, 0}, {1, 1}};
    }
}

static Shape turn(const Shape& cells) {
    Shape turned;
    int minR = 1000, minC = 1000;
    for (const auto& p : cells) {
        turned.push_back(make_pair(p.second, -p.first));
        minR = min(minR, turned.back().first);
        minC = min(minC, turned.back().second);
    }
    for (auto& p : turned) {
        p.first -= minR;
        p.second -= minC;
    }
    return turned;
}

static int bestFor(const Shape& cells, const vector<int>& top, const vector<int>& filled) {
    const int W = 12;
    int span = 0;
    vector<int> adds(4, 0);
    for (const auto& p : cells) {
        span = max(span, p.second);
        adds[p.first]++;
    }
    vector<int> cleared;
    for (int x = 0; x < W - span; x++) {
        int base = -1000;
        for (const auto& p : cells) {
            int rest = top[x + p.second] - p.first;
            base = max(base, rest);
        }
        int lines = 0;
        for (int row = 0; row < 4; row++)
            if (filled[base + row] + adds[row] == W) lines++;
        cleared.push_back(lines);
    }
    return *max_element(cleared.begin(), cleared.end());
}

class Solution {
public:
    int maxLinesCleared(vector<vector<int>>& board, char piece) {
        const int W = 12;
        int height = (int)board.size();
        vector<int> top(W, 0), filled(height + 4, 0);  // four empty rows above the stack
        for (int r = 0; r < height; r++)
            for (int c = 0; c < W; c++)
                if (board[r][c]) {
                    top[c] = r + 1;
                    filled[r]++;
                }
        Shape cells = baseShape(piece);
        int best = 0;
        for (int k = 0; k < 4; k++) {
            cells = turn(cells);
            best = max(best, bestFor(cells, top, filled));
        }
        return best;
    }
};
