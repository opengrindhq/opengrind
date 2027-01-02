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
            int value = nums[i];
            auto it = first.find(value);
            if (it != first.end()) {
                int start = it->second;  // never overwritten, so this is the earliest copy
                int gap = i - start;
                best = max(best, gap);
            } else {
                first[value] = i;
            }
        }
        return best;
    }
};
