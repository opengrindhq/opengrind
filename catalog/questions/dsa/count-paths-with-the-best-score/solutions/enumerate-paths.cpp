#include <string>
#include <vector>
using namespace std;

class Solution {
    const long long MOD = 1000000007LL;
    long long best = -1;  // the best score so far, -1 if no route has reached E
    long long ways = 0;   // how many routes reach it

    void walk(const vector<string>& board, int r, int c, int score) {
        if (r == 0 && c == 0) {
            int total = score;  // a finished route
            if (total > best) {
                best = total;
                ways = 1;
            } else if (total == best) {
                ways++;
            }
            return;
        }
        int dr[3] = {-1, 0, -1}, dc[3] = {0, -1, -1};
        for (int k = 0; k < 3; k++) {
            int nr = r + dr[k], nc = c + dc[k];
            if (nr >= 0 && nc >= 0 && board[nr][nc] != 'X') {
                char cell = board[nr][nc];
                walk(board, nr, nc, score + (cell >= '1' && cell <= '9' ? cell - '0' : 0));
            }
        }
    }

public:
    vector<int> pathsWithMaxScore(vector<string>& board) {
        int n = board.size();
        best = -1;
        ways = 0;
        walk(board, n - 1, n - 1, 0);
        if (best < 0) return {0, 0};
        return {(int)best, (int)(ways % MOD)};
    }
};
