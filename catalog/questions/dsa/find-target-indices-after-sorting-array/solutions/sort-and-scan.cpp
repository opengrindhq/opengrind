#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> targetIndices(vector<int>& nums, int target) {
        vector<int> ordered = nums;
        sort(ordered.begin(), ordered.end());
        vector<int> positions;
        for (int i = 0; i < (int)ordered.size(); i++) {
            int v = ordered[i];
            if (v == target) {
                positions.push_back(i);
            }
        }
        return positions;
    }
};
