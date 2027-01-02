#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maxEachRow(vector<vector<int>>& grid) {
        vector<int> result;
        for (size_t i = 0; i < grid.size(); i++) {
            vector<int> ordered = grid[i]; // a copy: the input stays as it was
            sort(ordered.begin(), ordered.end());
            int best = ordered.back();
            result.push_back(best);
        }
        return result;
    }
};
