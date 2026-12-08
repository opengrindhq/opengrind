#include <vector>
using namespace std;

class Solution {
public:
    vector<int> mostCompetitive(vector<int>& nums, int k) {
        vector<int> picks;
        int n = nums.size();
        for (int i = 0; i < n; i++) {
            while (!picks.empty() && picks.back() > nums[i] && (int)picks.size() - 1 + (n - i) >= k) {
                picks.pop_back();
            }
            if ((int)picks.size() < k) {
                picks.push_back(nums[i]);
            }
        }
        return picks;
    }
};
