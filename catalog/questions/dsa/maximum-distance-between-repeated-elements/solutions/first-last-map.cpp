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
            if (!first.count(value)) {
                first[value] = i;  // written once, so it stays the earliest copy
            }
            int start = first[value];
            int gap = i - start;  // 0 when this is the first copy
            best = max(best, gap);
        }
        return best;
    }
};
