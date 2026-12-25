#include <vector>
using namespace std;

class Solution {
public:
    int rowWithMostOnes(vector<vector<int>>& mat) {
        int bestRow = -1, bestOnes = 0;
        for (int r = 0; r < (int)mat.size(); r++) {
            int ones = 0;
            for (int cell : mat[r]) ones += cell;
            if (ones > bestOnes) {
                bestRow = r;
                bestOnes = ones;
            }
        }
        return bestRow;
    }
};
