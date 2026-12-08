#include <vector>
using namespace std;

class Solution {
public:
    int oddCells(int m, int n, vector<vector<int>>& indices) {
        vector<int> rowPicks(m, 0), colPicks(n, 0);
        for (auto& pick : indices) {
            rowPicks[pick[0]]++;
            colPicks[pick[1]]++;
        }
        int oddRows = 0, oddCols = 0;
        for (int p : rowPicks) oddRows += p % 2;
        for (int p : colPicks) oddCols += p % 2;
        // A cell's value is its row count plus its column count, so it is odd when exactly one of them is odd.
        return oddRows * (n - oddCols) + (m - oddRows) * oddCols;
    }
};
