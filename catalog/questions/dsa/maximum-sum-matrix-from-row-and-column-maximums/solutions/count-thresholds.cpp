#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxMatrixSum(vector<int>& rowMax, vector<int>& colMax) {
        int top = 0, colTop = 0;
        for (int v : rowMax) top = max(top, v);
        for (int v : colMax) colTop = max(colTop, v);
        if (top != colTop) return -1;
        vector<long long> rowCount(top + 1, 0), colCount(top + 1, 0);
        for (int v : rowMax) rowCount[v]++;
        for (int v : colMax) colCount[v]++;
        long long rowsAtLeast = rowMax.size(), colsAtLeast = colMax.size(), total = 0;
        for (int t = 1; t <= top; t++) {
            rowsAtLeast -= rowCount[t - 1];
            colsAtLeast -= colCount[t - 1];
            total += rowsAtLeast * colsAtLeast;
        }
        return total;
    }
};
