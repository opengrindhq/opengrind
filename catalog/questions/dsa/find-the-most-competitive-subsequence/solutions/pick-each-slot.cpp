#include <vector>
using namespace std;

class Solution {
public:
    vector<int> mostCompetitive(vector<int>& nums, int k) {
        vector<int> picks;
        int n = nums.size();
        int start = 0; // the first position the next pick may use
        for (int slot = 0; slot < k; slot++) {
            int after = k - slot - 1; // values that must still follow this pick
            int stop = n - after;
            int best = start;
            for (int i = start + 1; i < stop; i++) {
                if (nums[i] < nums[best]) {
                    best = i;
                }
            }
            picks.push_back(nums[best]);
            start = best + 1;
        }
        return picks;
    }
};
