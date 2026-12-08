#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int maxDistance(vector<int>& nums) {
        unordered_map<int, int> first;
        int best = 0;
        for (int i = 0; i < (int)nums.size(); i++) {
            auto it = first.find(nums[i]);
            if (it == first.end()) {
                first[nums[i]] = i;
            } else {
                best = max(best, i - it->second);
            }
        }
        return best;
    }
};
