#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int heightChecker(vector<int>& heights) {
        vector<int> expected = heights;
        sort(expected.begin(), expected.end());
        int mismatches = 0;
        for (size_t place = 0; place < heights.size(); place++) {
            if (heights[place] != expected[place]) mismatches++;
        }
        return mismatches;
    }
};
