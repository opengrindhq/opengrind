#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int matrixMedian(vector<vector<int>>& matrix) {
        vector<int> cells;
        for (auto& row : matrix) cells.insert(cells.end(), row.begin(), row.end());
        vector<int> values = cells;
        sort(values.begin(), values.end());
        int middle = (int)values.size() / 2; // positions count from 0, and the number of cells is odd
        return values[middle];
    }
};
