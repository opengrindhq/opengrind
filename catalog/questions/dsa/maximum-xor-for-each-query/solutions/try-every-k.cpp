#include <vector>
using namespace std;

class Solution {
public:
    vector<int> getMaximumXor(vector<int>& nums, int maximumBit) {
        int limit = 1 << maximumBit;
        int current = 0;
        for (int x : nums) current ^= x;
        int n = (int)nums.size();
        vector<int> answers;
        for (int i = 0; i < n; i++) {
            int best = 0;
            for (int k = 1; k < limit; k++) {
                if ((current ^ k) > (current ^ best)) best = k;
            }
            answers.push_back(best);
            current ^= nums[n - 1 - i];
        }
        return answers;
    }
};
