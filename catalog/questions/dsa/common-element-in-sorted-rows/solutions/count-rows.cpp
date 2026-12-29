#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int commonElement(vector<vector<int>>& matrix) {
        int rows = matrix.size();
        unordered_map<int, int> counts;
        for (int r = 0; r < rows; r++) {
            const vector<int>& row = matrix[r];
            unordered_set<int> seen;
            for (int c = 0; c < (int)row.size(); c++) {
                int value = row[c];
                bool repeat = seen.count(value) > 0;  // this row is already in the value's tally
                if (repeat) continue;
                seen.insert(value);
                int tally = counts[value] + 1;
                counts[value] = tally;
                if (tally == rows) return value;
            }
        }
        return -1;
    }
};
