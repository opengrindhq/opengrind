#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

typedef vector<pair<int, int>> Shape;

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
    Shape out;
    int minR = 1000, minC = 1000;
    for (const auto& p : cells) {
        out.push_back(make_pair(p.second, -p.first));
        minR = min(minR, out.back().first);
        minC = min(minC, out.back().second);
    }
    for (auto& p : out) {
        p.first -= minR;
        p.second -= minC;
    }
    return out;
}

static int bestFor(const Shape& cells, const vector<int>& top, const vector<int>& filled, int height) {
    const int W = 12;
    int span = 0;
    for (const auto& p : cells) span = max(span, p.second);
    int best = 0;
    for (int x = 0; x < W - span; x++) {
        int base = -1000;
        for (const auto& p : cells) base = max(base, top[x + p.second] - p.first);
        vector<int> added(height + 4, 0);
        for (const auto& p : cells) added[base + p.first]++;
        int lines = 0;
        for (int row = 0; row < height + 4; row++) {
            if (added[row] == 0) continue;
            int have = row < height ? filled[row] : 0;
            if (have + added[row] == W) lines++;
        }
        best = max(best, lines);
    }
    return best;
}

class Solution {
public:
    int maxLinesCleared(vector<vector<int>>& board, char piece) {
        const int W = 12;
        int height = (int)board.size();
        vector<int> top(W, 0), filled(height, 0);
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
            best = max(best, bestFor(cells, top, filled, height));
        }
        return best;
    }
};
