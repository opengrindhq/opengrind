#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> rowAndMaximumOnes(vector<vector<int>>& mat) {
        int bestIndex = 0;
        int bestCount = -1;
        for (int index = 0; index < (int)mat.size(); index++) {
            int count = accumulate(mat[index].begin(), mat[index].end(), 0);
            if (count > bestCount) {
                bestIndex = index;
                bestCount = count;
            }
        }
        return {bestIndex, bestCount};
    }
};
