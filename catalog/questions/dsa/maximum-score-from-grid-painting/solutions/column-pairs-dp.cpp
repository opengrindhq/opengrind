#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maximumScore(vector<vector<int>>& grid) {
        int n = grid.size();
        // prefix[c][r] is the sum of grid[0..r-1][c], the cells of column c above row r.
        vector<vector<long long>> prefix(n, vector<long long>(n + 1, 0));
        for (int c = 0; c < n; c++)
            for (int r = 0; r < n; r++) prefix[c][r + 1] = prefix[c][r] + grid[r][c];
        const long long NEG = -(1LL << 62);
        // best[b][a]: the best total so far, where column c is painted to height b and column c - 1 to height a.
        vector<vector<long long>> best(n + 1, vector<long long>(n + 1, NEG));
        for (int b = 0; b <= n; b++) best[b][0] = 0;
        for (int c = 0; c < n; c++) {
            const vector<long long>& pc = prefix[c];
            vector<vector<long long>> nxt(n + 1, vector<long long>(n + 1, NEG));
            for (int b = 0; b <= n; b++) {
                const vector<long long>& row = best[b];
                // Column c's white cells from row b up to max(a, d) score, with a the left height and d the right.
                vector<long long> suffix(n + 2, NEG);
                for (int a = n; a >= 0; a--) {
                    long long v = row[a];
                    if (v > NEG) {
                        if (a > b) v += pc[a] - pc[b];
                        suffix[a] = max(suffix[a + 1], v);
                    } else {
                        suffix[a] = suffix[a + 1];
                    }
                }
                long long run = NEG;
                for (int d = 0; d <= n; d++) {
                    if (row[d] > run) run = row[d];
                    long long value = NEG;
                    if (run > NEG) value = run + (d > b ? pc[d] - pc[b] : 0);
                    if (suffix[d + 1] > value) value = suffix[d + 1];
                    nxt[d][b] = value;
                }
            }
            best = nxt;
        }
        // After the last column the current height must be 0, the empty column past the grid.
        long long answer = 0;
        for (int a = 0; a <= n; a++) answer = max(answer, best[0][a]);
        return answer;
    }
};
