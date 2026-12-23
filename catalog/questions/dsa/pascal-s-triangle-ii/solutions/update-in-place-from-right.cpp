#include <vector>
using namespace std;

class Solution {
public:
    vector<int> getRow(int rowIndex) {
        vector<int> row(rowIndex + 1, 1);
        for (int i = 2; i <= rowIndex; i++) {
            // Right to left: the entry on the left has not changed yet, so it still holds the row above.
            for (int j = i - 1; j > 0; j--) {
                int old = row[j];
                int left = row[j - 1];
                row[j] = old + left;
            }
        }
        return row;
    }
};
