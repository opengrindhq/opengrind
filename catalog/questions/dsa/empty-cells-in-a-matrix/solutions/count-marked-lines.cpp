#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> emptyCellsAfterTasks(int n, vector<int>& rows, vector<int>& cols) {
        set<int> markedRows, markedCols;
        vector<long long> out;
        for (size_t t = 0; t < rows.size(); t++) {
            markedRows.insert(rows[t]);
            markedCols.insert(cols[t]);
            out.push_back((long long)(n - (int)markedRows.size()) * (long long)(n - (int)markedCols.size()));
        }
        return out;
    }
};
