#include <vector>
using namespace std;

class Solution {
public:
    int returnToBoundaryCount(vector<int>& nums) {
        int count = 0;
        int n = nums.size();
        for (int made = 1; made <= n; made++) {
            int position = 0;
            // Walk the first `made` moves again from the boundary.
            for (int i = 0; i < made; i++) {
                position += nums[i];
            }
            if (position == 0) count++;
        }
        return count;
    }
};
