#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countGoodRectangles(vector<vector<int>>& rectangles) {
        int best = 0, count = 0;
        for (const vector<int>& rectangle : rectangles) {
            int side = min(rectangle[0], rectangle[1]);
            if (side > best) {
                best = side;
                count = 1;
            } else if (side == best) {
                count++;
            }
        }
        return count;
    }
};
