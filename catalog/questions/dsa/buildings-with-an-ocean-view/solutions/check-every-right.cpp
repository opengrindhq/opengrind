#include <vector>
using namespace std;

class Solution {
public:
    vector<int> oceanViewBuildings(vector<int>& heights) {
        vector<int> result;
        for (int i = 0; i < (int)heights.size(); i++) {
            bool hasView = true;
            for (int j = i + 1; j < (int)heights.size(); j++) {
                if (heights[j] >= heights[i]) {
                    hasView = false;
                    break;
                }
            }
            if (hasView) result.push_back(i);
        }
        return result;
    }
};
