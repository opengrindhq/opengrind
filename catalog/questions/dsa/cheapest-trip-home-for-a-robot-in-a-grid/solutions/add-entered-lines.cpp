#include <vector>
using namespace std;

class Solution {
public:
    int cheapestTripHome(vector<int>& startPos, vector<int>& homePos, vector<int>& rowCosts, vector<int>& colCosts) {
        int row = startPos[0], col = startPos[1];
        int homeRow = homePos[0], homeCol = homePos[1];
        int total = 0;
        // Walk straight home, paying for each line as we enter it. The start lines are never entered.
        while (row != homeRow || col != homeCol) {
            int paid;
            if (row != homeRow) {
                row += homeRow > row ? 1 : -1;
                paid = rowCosts[row];
            } else {
                col += homeCol > col ? 1 : -1;
                paid = colCosts[col];
            }
            total += paid;
        }
        return total;
    }
};
