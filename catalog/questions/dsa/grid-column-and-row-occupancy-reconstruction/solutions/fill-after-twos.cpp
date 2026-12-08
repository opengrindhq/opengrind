#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> reconstructOccupancy(vector<int>& columnCounts, int top, int bottom) {
        int n = columnCounts.size();
        vector<int> topRow(n, 0), bottomRow(n, 0), singles;
        for (int i = 0; i < n; i++) {
            if (columnCounts[i] == 2) {
                topRow[i] = 1;
                bottomRow[i] = 1;
                top--;
                bottom--;
            } else if (columnCounts[i] == 1) {
                singles.push_back(i);
            }
        }
        if (top < 0 || bottom < 0 || top + bottom != (int)singles.size()) return {};
        for (int k = 0; k < (int)singles.size(); k++) {
            if (k < top) topRow[singles[k]] = 1;
            else bottomRow[singles[k]] = 1;
        }
        return {topRow, bottomRow};
    }
};
