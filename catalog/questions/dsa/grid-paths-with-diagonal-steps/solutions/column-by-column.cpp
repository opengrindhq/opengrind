#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countPaths(int w, int h, int a, int b) {
        const long long mod = 1000000007LL;
        // ways[x][y]: paths from (0, 0) to (x, y)
        vector<vector<long long>> ways(w, vector<long long>(h, 0));
        ways[0][0] = 1;
        for (int x = 1; x < w; x++) {
            for (int y = 0; y < h; y++) {
                long long fromBelow = y > 0 ? ways[x - 1][y - 1] : 0;
                long long fromSame = ways[x - 1][y];
                long long fromAbove = y + 1 < h ? ways[x - 1][y + 1] : 0;
                ways[x][y] = (fromBelow + fromSame + fromAbove) % mod;
            }
        }
        // back[col][row]: paths from (col, row) to (w - 1, 0)
        vector<vector<long long>> back(w, vector<long long>(h, 0));
        back[w - 1][0] = 1;
        for (int col = w - 2; col >= 0; col--) {
            for (int row = 0; row < h; row++) {
                long long toBelow = row > 0 ? back[col + 1][row - 1] : 0;
                long long toSame = back[col + 1][row];
                long long toAbove = row + 1 < h ? back[col + 1][row + 1] : 0;
                back[col][row] = (toBelow + toSame + toAbove) % mod;
            }
        }
        long long arriving = ways[a][b];
        long long leaving = back[a][b];
        long long through = arriving * leaving % mod;  // any way in joins any way out
        return {(int)ways[w - 1][0], (int)through};
    }
};
