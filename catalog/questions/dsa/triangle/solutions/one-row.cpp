#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumTotal(vector<vector<int>>& triangle) {
        vector<int> best = triangle.back();
        for (int r = (int)triangle.size() - 2; r >= 0; r--) {
            for (int j = 0; j <= r; j++) {
                best[j] = triangle[r][j] + min(best[j], best[j + 1]);
            }
        }
        return best[0];
    }
};
