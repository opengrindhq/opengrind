#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countGoodRectangles(vector<vector<int>>& rectangles) {
        vector<int> sides;
        for (const vector<int>& rectangle : rectangles) {
            int side = min(rectangle[0], rectangle[1]);
            sides.push_back(side);
        }
        int best = *max_element(sides.begin(), sides.end());
        int count = 0;
        for (int side : sides) {
            if (side == best) {
                count++;
            }
        }
        return count;
    }
};
