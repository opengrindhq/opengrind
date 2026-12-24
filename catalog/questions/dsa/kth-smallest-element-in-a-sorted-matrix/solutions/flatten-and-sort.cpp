#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int kthSmallest(vector<vector<int>>& matrix, int k) {
        vector<int> values;
        for (auto& row : matrix) {
            values.insert(values.end(), row.begin(), row.end());
        }
        sort(values.begin(), values.end());
        int position = k - 1;  // places are counted from 1, positions from 0
        return values[position];
    }
};
