#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countZerosBetweenOnes(vector<int>& nums, vector<vector<int>>& queries) {
        vector<int> result;
        for (auto& q : queries) {
            int l = q[0], r = q[1];
            bool seenOne = false;
            int waiting = 0, count = 0;
            for (int i = l; i <= r; i++) {
                int added = 0;
                if (nums[i] == 1) {
                    // Every waiting zero now has a 1 on both sides.
                    added = waiting;
                    count += added;
                    waiting = 0;
                    seenOne = true;
                } else if (seenOne) {
                    waiting++;
                }
            }
            result.push_back(count);
        }
        return result;
    }
};
