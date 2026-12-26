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
        int oddRows = 0;
        for (int p : rowPicks) oddRows += p % 2;
        int evenRows = m - oddRows;
        int oddCols = 0;
        for (int p : colPicks) oddCols += p % 2;
        int evenCols = n - oddCols;
        // A cell's value is its row's picks plus its column's picks, so it is odd when exactly one of the two is odd.
        return oddRows * evenCols + evenRows * oddCols;
    }
};
