#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maximumScore(vector<vector<int>>& grid) {
        int n = grid.size();
        const long long NEG = -(1LL << 62);
        // best[b][a]: the best total so far, where column c is painted to height b and column c - 1 to height a.
        // Columns before c - 1 are already scored. Heights run from 0 (nothing painted) to n (all painted).
        vector<vector<long long>> best(n + 1, vector<long long>(n + 1, NEG));
        for (int b = 0; b <= n; b++) best[b][0] = 0;
        for (int c = 0; c < n; c++) {
            // prefix[r] is the sum of grid[0..r-1][c], the cells of column c above row r.
            vector<long long> prefix(n + 1, 0);
            for (int r = 0; r < n; r++) prefix[r + 1] = prefix[r] + grid[r][c];
            vector<vector<long long>> nxt(n + 1, vector<long long>(n + 1, 0));
            for (int b = 0; b <= n; b++) {
                const vector<long long>& row = best[b];
                // gain[h]: what column c scores when its taller neighbour has height h, its white cells from row b to h - 1.
                vector<long long> gain(n + 1);
                for (int h = 0; h <= n; h++) gain[h] = max(0LL, prefix[h] - prefix[b]);
                // shorter[d]: the best total before column c over left heights a <= d. The right height d decides the gain.
                vector<long long> shorter(row);
                for (int d = 1; d <= n; d++) shorter[d] = max(shorter[d - 1], row[d]);
                // taller[d + 1]: the best total with column c, over left heights a > d. The left height decides the gain.
                vector<long long> taller(n + 2, NEG);
                for (int a = n; a >= 0; a--) taller[a] = max(taller[a + 1], row[a] + gain[a]);
                for (int d = 0; d <= n; d++) nxt[d][b] = max(shorter[d] + gain[d], taller[d + 1]);
            }
            best = nxt;
        }
        // The empty column past the grid can't be painted, so only next height 0 counts.
        return *max_element(best[0].begin(), best[0].end());
    }
};
