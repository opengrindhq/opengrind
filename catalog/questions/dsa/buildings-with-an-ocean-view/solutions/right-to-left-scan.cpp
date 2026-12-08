#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> oceanViewBuildings(vector<int>& heights) {
        vector<int> result;
        int tallest = 0;
        for (int i = (int)heights.size() - 1; i >= 0; i--) {
            if (heights[i] > tallest) {
                result.push_back(i);
                tallest = heights[i];
            }
        }
        reverse(result.begin(), result.end());
        return result;
    }
};
