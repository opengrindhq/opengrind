#include <vector>
using namespace std;

class Solution {
public:
    int maximizeGreatness(vector<int>& nums) {
        int n = nums.size();
        vector<bool> used(n, false);
        int wins = 0;
        for (int target : nums) {
            int best = -1;  // index of the smallest unused value that beats target
            for (int j = 0; j < n; j++) {
                int value = nums[j];
                if (!used[j] && value > target && (best == -1 || value < nums[best])) {
                    best = j;
                }
            }
            if (best != -1) {
                used[best] = true;
                wins++;
            }
        }
        return wins;
    }
};
