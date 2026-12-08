#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int jump(vector<int>& nums) {
        int jumps = 0, reach = 0, edge = 0;
        for (int i = 0; i + 1 < (int)nums.size(); i++) {
            edge = max(edge, i + nums[i]);
            if (i == reach) {
                jumps++;
                reach = edge;
            }
        }
        return jumps;
    }
};
