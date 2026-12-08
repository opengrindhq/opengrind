#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int longestEqualSubarray(vector<int>& nums, int k) {
        unordered_map<int, vector<int>> spots;
        for (int i = 0; i < (int)nums.size(); i++) {
            spots[nums[i]].push_back(i);
        }
        int best = 0;
        for (auto& entry : spots) {
            vector<int>& at = entry.second;
            int left = 0;
            for (int right = 0; right < (int)at.size(); right++) {
                // The other values between the window's ends are the deletions it needs.
                while ((at[right] - at[left] + 1) - (right - left + 1) > k) {
                    left++;
                }
                best = max(best, right - left + 1);
            }
        }
        return best;
    }
};
