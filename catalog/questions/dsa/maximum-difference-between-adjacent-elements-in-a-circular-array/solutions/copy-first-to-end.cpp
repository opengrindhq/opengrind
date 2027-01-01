#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int maxAdjacentDistance(vector<int>& nums) {
        vector<int> line = nums;
        line.push_back(nums[0]); // the first number again, so the last one has a next
        int best = 0;
        for (int i = 0; i < (int)nums.size(); i++) {
            int gap = abs(line[i] - line[i + 1]);
            best = max(best, gap);
        }
        return best;
    }
};
