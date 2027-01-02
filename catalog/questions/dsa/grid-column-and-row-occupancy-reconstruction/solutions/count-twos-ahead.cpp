#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> reconstructOccupancy(vector<int>& columnCounts, int top, int bottom) {
        int n = columnCounts.size();
        vector<int> topRow(n, 0), bottomRow(n, 0);
        for (int i = 0; i < n; i++) {
            if (columnCounts[i] == 2) {
                topRow[i] = 1;
                bottomRow[i] = 1;
                top--;
                bottom--;
            } else if (columnCounts[i] == 1) {
                // Every later column with two houses needs one house from the top row.
                int twosAhead = 0;
                for (int j = i + 1; j < n; j++) {
                    if (columnCounts[j] == 2) twosAhead++;
                }
                if (top > twosAhead) {
                    topRow[i] = 1;
                    top--;
                } else {
                    bottomRow[i] = 1;
                    bottom--;
                }
            }
        }
        if (top != 0 || bottom != 0) return {};
        return {topRow, bottomRow};
    }
};
