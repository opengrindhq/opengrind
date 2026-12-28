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
                    int free = n - colsFixed;  // the rest of this row belongs to later column queries
                    total += (long long)value * free;
                }
            } else if (!colFixed[index]) {
                colFixed[index] = true;
                colsFixed++;
                int free = n - rowsFixed;  // the rest of this column belongs to later row queries
                total += (long long)value * free;
            }
        }
        return total;
    }
};
