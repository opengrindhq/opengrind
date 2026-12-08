#include <vector>
using namespace std;

class Solution {
public:
    long long matrixSumQueries(int n, vector<vector<int>>& queries) {
        vector<bool> rowFixed(n, false), colFixed(n, false);
        int rowsFixed = 0, colsFixed = 0;
        long long total = 0;
        for (int q = (int)queries.size() - 1; q >= 0; q--) {
            int kind = queries[q][0], index = queries[q][1], value = queries[q][2];
            if (kind == 0) {
                if (!rowFixed[index]) {
                    rowFixed[index] = true;
                    rowsFixed++;
                    total += (long long)value * (n - colsFixed);
                }
            } else if (!colFixed[index]) {
                colFixed[index] = true;
                colsFixed++;
                total += (long long)value * (n - rowsFixed);
            }
        }
        return total;
    }
};
