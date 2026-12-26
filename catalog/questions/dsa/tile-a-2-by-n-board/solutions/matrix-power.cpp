#include <vector>
using namespace std;

const long long MOD = 1000000007LL;

class Solution {
public:
    int countTilings(long long n) {
        // The part joined so far. No columns yet: joining this to a block changes nothing.
        vector<vector<long long>> joined = {{1, 0}, {0, 1}};
        // The next block, one column wide. It doubles in width on every pass.
        vector<vector<long long>> block = {{1, 1}, {1, 0}};
        while (n > 0) {
            if (n & 1) {
                joined = multiply(joined, block);
            }
            block = multiply(block, block);
            n >>= 1;
        }
        return (int)joined[0][0];
    }

private:
    // A table holds four counts for a block of columns. In row 1, a horizontal pair took the left end column.
    // In column 1, one took the right end column. Multiplying two tables joins their blocks.
    vector<vector<long long>> multiply(const vector<vector<long long>>& x, const vector<vector<long long>>& y) {
        vector<vector<long long>> z(2, vector<long long>(2, 0));
        for (int i = 0; i < 2; i++) {
            for (int j = 0; j < 2; j++) {
                for (int k = 0; k < 2; k++) {
                    z[i][j] = (z[i][j] + x[i][k] * y[k][j]) % MOD;
                }
            }
        }
        return z;
    }
};
