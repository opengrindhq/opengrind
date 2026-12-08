#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maxEachRow(vector<vector<int>>& grid) {
        vector<int> result;
        for (const vector<int>& row : grid) {
            int best = row[0];
            for (size_t j = 1; j < row.size(); j++) {
                best = max(best, row[j]);
            }
            result.push_back(best);
        }
        return result;
    }
};
