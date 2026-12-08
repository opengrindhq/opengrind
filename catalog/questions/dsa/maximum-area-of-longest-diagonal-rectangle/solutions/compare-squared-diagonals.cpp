#include <vector>
using namespace std;

class Solution {
public:
    int areaOfMaxDiagonal(vector<vector<int>>& dimensions) {
        int bestDiagonal = -1, bestArea = 0;
        for (auto& rect : dimensions) {
            int length = rect[0], width = rect[1];
            int diagonal = length * length + width * width;
            int area = length * width;
            if (diagonal > bestDiagonal || (diagonal == bestDiagonal && area > bestArea)) {
                bestDiagonal = diagonal;
                bestArea = area;
            }
        }
        return bestArea;
    }
};
