#include <vector>
using namespace std;

class Solution {
public:
    vector<int> getRow(int rowIndex) {
        vector<vector<int>> rows = {{1}};
        for (int i = 1; i <= rowIndex; i++) {
            const vector<int>& above = rows[i - 1];
            vector<int> row = {1};
            for (int j = 1; j < i; j++) {
                int left = above[j - 1];
                int right = above[j];
                int entry = left + right;
                row.push_back(entry);
            }
            row.push_back(1);
            rows.push_back(row);
        }
        return rows[rowIndex];
    }
};
