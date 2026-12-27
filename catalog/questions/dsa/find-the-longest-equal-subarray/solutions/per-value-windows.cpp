#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int longestEqualSubarray(vector<int>& nums, int k) {
        unordered_map<int, vector<int>> positions;
        for (int i = 0; i < (int)nums.size(); i++) {
            positions[nums[i]].push_back(i);
        }
        int best = 0;
        for (auto& [value, spots] : positions) {
            int left = 0;
            for (int right = 0; right < (int)spots.size(); right++) {
                int kept = right - left + 1;
                int deleted = spots[right] - spots[left] + 1 - kept;  // the other values in the stretch
                while (deleted > k) {
                    left++;
                    kept = right - left + 1;
                    deleted = spots[right] - spots[left] + 1 - kept;
                }
                best = max(best, kept);
            }
        }
        return best;
    }
};
