#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findMissingAndRepeatedValues(vector<vector<int>>& grid) {
        int size = (int)(grid.size() * grid.size());
        vector<int> counts(size + 1, 0);  // counts[0] is never used
        for (auto& row : grid) {
            for (int value : row) counts[value]++;
        }
        int repeated = 0, missing = 0;
        for (int value = 1; value <= size; value++) {
            if (counts[value] == 2) {
                repeated = value;
            } else if (counts[value] == 0) {
                missing = value;
            }
        }
        return {repeated, missing};
    }
};
