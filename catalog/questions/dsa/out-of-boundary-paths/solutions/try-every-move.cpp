class Solution {
    static constexpr long long MOD = 1000000007LL;
    // down, up, right, left
    const int dr[4] = {1, -1, 0, 0};
    const int dc[4] = {0, 0, 1, -1};

    long long walk(int m, int n, int r, int c, int movesLeft) {
        long long exits = 0;   // moves from this cell that leave the grid: each ends one path
        long long onward = 0;  // paths that stay on now and leave on a later move
        for (int way = 0; way < 4; way++) {
            int nr = r + dr[way], nc = c + dc[way];
            if (nr < 0 || nr >= m || nc < 0 || nc >= n)
                exits++;
            else if (movesLeft > 1)
                onward += walk(m, n, nr, nc, movesLeft - 1);
        }
        long long total = (exits + onward) % MOD;
        return total;
    }

public:
    int findPaths(int m, int n, int maxMove, int startRow, int startColumn) {
        if (maxMove == 0) return 0;
        long long answer = walk(m, n, startRow, startColumn, maxMove);
        return (int)answer;
    }
};
