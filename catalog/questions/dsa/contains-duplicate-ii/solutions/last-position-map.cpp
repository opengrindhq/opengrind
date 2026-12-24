#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    bool containsNearbyDuplicate(vector<int>& nums, int k) {
        unordered_map<int, int> lastSeen;
        for (int i = 0; i < (int)nums.size(); i++) {
            int value = nums[i];
            auto found = lastSeen.find(value); // the nearest earlier copy, if there is one
            if (found != lastSeen.end()) {
                int last = found->second;
                int gap = i - last;
                if (gap <= k) {
                    return true;
                }
            }
            lastSeen[value] = i;
        }
        return false;
    }
};
