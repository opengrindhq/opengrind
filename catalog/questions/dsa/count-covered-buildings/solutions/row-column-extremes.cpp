#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int countCovered(int n, vector<int>& xs, vector<int>& ys) {
        vector<int> rowLo(n + 1, n + 1), rowHi(n + 1, 0), colLo(n + 1, n + 1), colHi(n + 1, 0);
        for (size_t i = 0; i < xs.size(); i++) {
            int x = xs[i], y = ys[i];
            rowLo[y] = min(rowLo[y], x);
            rowHi[y] = max(rowHi[y], x);
            colLo[x] = min(colLo[x], y);
            colHi[x] = max(colHi[x], y);
        }
        int count = 0;
        for (size_t i = 0; i < xs.size(); i++) {
            int x = xs[i], y = ys[i];
            if (rowLo[y] < x && x < rowHi[y] && colLo[x] < y && y < colHi[x]) count++;
        }
        return count;
    }
};
