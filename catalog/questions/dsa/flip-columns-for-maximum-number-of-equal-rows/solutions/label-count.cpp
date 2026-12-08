#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    int maxEqualRowsAfterFlips(vector<vector<int>>& matrix) {
        map<vector<int>, int> counts;
        int best = 0;
        for (const vector<int>& row : matrix) {
            vector<int> label(row.size());
            for (size_t j = 0; j < row.size(); j++) label[j] = row[j] ^ row[0];
            best = max(best, ++counts[label]);
        }
        return best;
    }
};
