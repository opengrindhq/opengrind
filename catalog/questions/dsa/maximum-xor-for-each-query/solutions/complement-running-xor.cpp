#include <vector>
using namespace std;

class Solution {
public:
    vector<int> getMaximumXor(vector<int>& nums, int maximumBit) {
        int mask = (1 << maximumBit) - 1;
        int current = 0;
        for (int x : nums) current ^= x;
        vector<int> answers;
        answers.reserve(nums.size());
        for (int i = (int)nums.size() - 1; i >= 0; i--) {
            answers.push_back(current ^ mask);
            current ^= nums[i];
        }
        return answers;
    }
};
