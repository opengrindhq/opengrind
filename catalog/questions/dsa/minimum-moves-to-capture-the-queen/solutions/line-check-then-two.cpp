#include <cstdlib>
#include <algorithm>
using namespace std;

class Solution {
public:
    int minMovesToCaptureTheQueen(int a, int b, int c, int d, int e, int f) {
        auto between = [](int x, int lo, int hi) { return min(lo, hi) < x && x < max(lo, hi); };

        // The rook needs the queen's row or column, without the bishop on that line between them.
        bool bishopColBetween = between(d, b, f);
        bool rowClear = a == e && !(c == a && bishopColBetween);
        bool bishopRowBetween = between(c, a, e);
        bool columnClear = b == f && !(d == b && bishopRowBetween);

        // The bishop needs a diagonal of the queen: as many rows away as columns, without the rook between them.
        int rowsAway = abs(c - e);
        int colsAway = abs(d - f);
        bool rookRowBetween = between(a, c, e);
        bool rookOnDiagonal = (a - c) * (f - d) == (b - d) * (e - c);
        bool diagonalClear = rowsAway == colsAway && !(rookOnDiagonal && rookRowBetween);

        // With no clear line, one move always opens one, and the next move captures.
        int moves = (rowClear || columnClear || diagonalClear) ? 1 : 2;
        return moves;
    }
};
