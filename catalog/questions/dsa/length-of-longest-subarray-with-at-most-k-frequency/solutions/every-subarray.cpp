#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSubarrayLength(vector<int>& nums, int k) {
        int best = 0;
        for (int start = 0; start < (int)nums.size(); start++) {
            unordered_map<int, int> counts;
            for (int end = start; end < (int)nums.size(); end++) {
                int value = nums[end];
                counts[value]++;
                if (counts[value] > k) break;
                int length = end - start + 1;
                best = max(best, length);
            }
        }
        return best;
    }
};
