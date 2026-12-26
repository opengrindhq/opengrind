#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sortMatrix(vector<vector<int>>& mat) {
        vector<int> values;
        for (auto& row : mat) {
            values.insert(values.end(), row.begin(), row.end());
        }
        sort(values.begin(), values.end());
        return values;
    }
};
