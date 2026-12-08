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
            count[x]++;
        }
        int top = 0;
        for (auto& [x, c] : count) top = max(top, c);
        int best = nums.size();
        for (auto& [x, c] : count) {
            if (c == top) best = min(best, last[x] - first[x] + 1);
        }
        return best;
    }
};
