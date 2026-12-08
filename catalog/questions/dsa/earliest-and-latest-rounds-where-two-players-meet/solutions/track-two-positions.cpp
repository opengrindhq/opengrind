#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> earliestAndLatest(int n, int firstPlayer, int secondPlayer) {
        pair<int, int> r = solve(n, firstPlayer, secondPlayer);
        return {r.first, r.second};
    }

private:
    bool known[29][29][29] = {};
    pair<int, int> memo[29][29][29];

    // A surviving player counts before the first chosen player (1, 0), between them (0, 1), or after both (0, 0).
    static pair<int, int> place(int p, int l, int r) {
        if (p < l) return {1, 0};
        if (p > l && p < r) return {0, 1};
        return {0, 0};
    }

    // Rounds until the two chosen players meet, as (earliest, latest), from a row of m players. Positions are 1-based.
    pair<int, int> solve(int m, int l, int r) {
        if (l + r == m + 1) return {1, 1};
        if (known[m][l][r]) return memo[m][l][r];
        bool reach[30][30] = {};
        reach[0][0] = true;
        for (int i = 1; i <= m / 2; i++) {
            int j = m + 1 - i;
            // A pair holding a chosen player: that player always goes on.
            if (i == l || i == r || j == l || j == r) continue;
            bool next[30][30] = {};
            for (int a = 0; a < 30; a++)
                for (int b = 0; b < 30; b++)
                    if (reach[a][b])
                        for (int p : {i, j}) {
                            pair<int, int> d = place(p, l, r);
                            next[a + d.first][b + d.second] = true;
                        }
            for (int a = 0; a < 30; a++)
                for (int b = 0; b < 30; b++)
                    reach[a][b] = next[a][b];
        }
        if (m % 2 == 1) {
            int mid = (m + 1) / 2;
            if (mid != l && mid != r) {
                bool next[30][30] = {};
                pair<int, int> d = place(mid, l, r);
                for (int a = 0; a < 30; a++)
                    for (int b = 0; b < 30; b++)
                        if (reach[a][b]) next[a + d.first][b + d.second] = true;
                for (int a = 0; a < 30; a++)
                    for (int b = 0; b < 30; b++)
                        reach[a][b] = next[a][b];
            }
        }
        int nextRows = (m + 1) / 2;
        int lo = 1 << 30, hi = 0;
        for (int a = 0; a < 30; a++)
            for (int b = 0; b < 30; b++)
                if (reach[a][b]) {
                    pair<int, int> sub = solve(nextRows, a + 1, a + b + 2);
                    lo = min(lo, sub.first);
                    hi = max(hi, sub.second);
                }
        memo[m][l][r] = {lo + 1, hi + 1};
        known[m][l][r] = true;
        return memo[m][l][r];
    }
};
