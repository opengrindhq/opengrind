#include <vector>
using namespace std;

class Solution {
public:
    vector<int> targetIndices(vector<int>& nums, int target) {
        int below = 0, equal = 0;
        for (int v : nums) {
            if (v < target) {
                below++;
            } else if (v == target) {
                equal++;
            }
        }
        vector<int> positions;
        for (int i = 0; i < equal; i++) {
            positions.push_back(below + i);
        }
        return positions;
    }
};
