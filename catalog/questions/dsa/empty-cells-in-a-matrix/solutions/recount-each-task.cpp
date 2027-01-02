#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> emptyCellsAfterTasks(int n, vector<int>& rows, vector<int>& cols) {
        vector<bool> markedRows(n, false), markedCols(n, false);
        vector<long long> out;
        for (size_t t = 0; t < rows.size(); t++) {
            markedRows[rows[t]] = true;
            markedCols[cols[t]] = true;
            int freeCols = 0;
            for (int j = 0; j < n; j++) {
                if (!markedCols[j]) freeCols++;
            }
            vector<int> emptyInRow(n, 0);
            long long empty = 0;
            for (int i = 0; i < n; i++) {
                if (!markedRows[i]) emptyInRow[i] = freeCols;
                empty += emptyInRow[i];
            }
            out.push_back(empty);
        }
        return out;
    }
};
