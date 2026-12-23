#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findMissingAndRepeatedValues(vector<vector<int>>& grid) {
        vector<int> values;
        for (auto& row : grid) {
            for (int value : row) values.push_back(value);
        }
        sort(values.begin(), values.end());
        int repeated = 0, missing = 0;
        int expected = 1;  // the smallest number not yet accounted for
        for (int i = 0; i < (int)values.size(); i++) {
            int value = values[i];
            if (value == expected) {
                expected++;
            } else if (value == expected - 1) {  // the number just met, again
                repeated = value;
            } else {  // the values jumped past expected, so it never comes
                missing = expected;
                expected = value + 1;
            }
        }
        if (missing == 0) missing = expected;  // nothing was skipped, so the largest number is missing
        return {repeated, missing};
    }
};
