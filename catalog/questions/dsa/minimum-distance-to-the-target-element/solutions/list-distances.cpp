#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int getMinDistance(vector<int>& nums, int target, int start) {
        vector<int> distances;
        for (int i = 0; i < (int)nums.size(); i++) {
            if (nums[i] == target) {
                int distance = abs(i - start);
                distances.push_back(distance);
            }
        }
        int best = *min_element(distances.begin(), distances.end());
        return best;
    }
};
