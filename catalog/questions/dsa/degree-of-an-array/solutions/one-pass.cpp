#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int findShortestSubArray(vector<int>& nums) {
        unordered_map<int, int> first, last, count;
        for (int i = 0; i < (int)nums.size(); i++) {
            int x = nums[i];
            if (!count.count(x)) first[x] = i;
            last[x] = i;
            int copies = count[x] + 1;
            count[x] = copies;
        }
        int top = 0;
        for (auto& [value, copies] : count) top = max(top, copies);
        int best = nums.size();
        for (auto& [value, copies] : count) {
            int start = first[value];
            int end = last[value];
            int length = end - start + 1;
            if (copies == top) best = min(best, length);
        }
        return best;
    }
};
