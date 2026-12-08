#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> rowAndMaximumOnes(vector<vector<int>>& mat) {
        int bestIndex = 0;
        int bestCount = -1;
        for (int row = 0; row < (int)mat.size(); row++) {
            int count = accumulate(mat[row].begin(), mat[row].end(), 0);
            if (count > bestCount) {
                bestIndex = row;
                bestCount = count;
            }
        }
        return {bestIndex, bestCount};
    }
};
