#include <vector>
using namespace std;

class Solution {
public:
    vector<int> constructRectangle(int area) {
        vector<int> best = {area, 1};
        for (int width = 1; width <= area; width++) {
            int remainder = area % width;
            if (remainder == 0) {
                int length = area / width;
                if (width <= length) best = {length, width};
            }
        }
        return best;
    }
};
