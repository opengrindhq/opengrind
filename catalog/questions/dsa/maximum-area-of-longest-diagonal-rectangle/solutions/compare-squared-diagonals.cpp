#include <vector>
using namespace std;

class Solution {
public:
    int areaOfMaxDiagonal(vector<vector<int>>& dimensions) {
        int bestSquareSum = -1, bestArea = 0;
        for (auto& rect : dimensions) {
            int length = rect[0], width = rect[1];
            int squareSum = length * length + width * width;
            int area = length * width;
            if (squareSum > bestSquareSum || (squareSum == bestSquareSum && area > bestArea)) {
                bestSquareSum = squareSum;
                bestArea = area;
            }
        }
        return bestArea;
    }
};
