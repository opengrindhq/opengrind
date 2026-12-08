#include <algorithm>
#include <map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int largestOverlap(vector<vector<int>>& img1, vector<vector<int>>& img2) {
        vector<pair<int, int>> black1, black2;
        for (int r = 0; r < (int)img1.size(); r++)
            for (int c = 0; c < (int)img1[r].size(); c++)
                if (img1[r][c] == 1) black1.push_back({r, c});
        for (int r = 0; r < (int)img2.size(); r++)
            for (int c = 0; c < (int)img2[r].size(); c++)
                if (img2[r][c] == 1) black2.push_back({r, c});
        // A slide that lines up one black cell from each picture is the difference between their positions.
        map<pair<int, int>, int> slides;
        int best = 0;
        for (auto [r1, c1] : black1) {
            for (auto [r2, c2] : black2) {
                best = max(best, ++slides[{r2 - r1, c2 - c1}]);
            }
        }
        return best;
    }
};
