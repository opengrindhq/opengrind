#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> generate(int numRows) {
        vector<vector<int>> rows;
        for (int i = 0; i < numRows; i++) {
            vector<int> row(i + 1, 1);  // both ends are 1; the middle is written below
            for (int j = 1; j < i; j++) {
                int aboveLeft = rows[i - 1][j - 1];
                int above = rows[i - 1][j];
                row[j] = aboveLeft + above;
            }
            rows.push_back(row);
        }
        return rows;
    }
};
