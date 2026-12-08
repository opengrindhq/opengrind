#include <vector>
using namespace std;

class Solution {
public:
    int rowWithMostOnes(vector<vector<int>>& mat) {
        int bestRow = -1, bestOnes = 0;
        for (int r = 0; r < (int)mat.size(); r++) {
            const vector<int>& row = mat[r];
            int width = row.size();
            int j = width - bestOnes - 1;
            if (j < 0 || row[j] == 0) continue;
            int ones = bestOnes + 1;
            while (ones < width && row[width - ones - 1] == 1) ones++;
            bestRow = r;
            bestOnes = ones;
        }
        return bestRow;
    }
};
