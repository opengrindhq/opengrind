#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> emptyCellsAfterTasks(int n, vector<int>& rows, vector<int>& cols) {
        unordered_set<int> markedRows, markedCols;
        vector<long long> out;
        for (size_t t = 0; t < rows.size(); t++) {
            markedRows.insert(rows[t]);
            markedCols.insert(cols[t]);
            long long freeRows = n - (int)markedRows.size();
            long long freeCols = n - (int)markedCols.size();
            out.push_back(freeRows * freeCols);
        }
        return out;
    }
};
