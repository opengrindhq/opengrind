#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int sumCounts(vector<int>& nums) {
        int total = 0;
        int n = nums.size();
        for (int start = 0; start < n; start++) {
            unordered_set<int> seen;
            for (int end = start; end < n; end++) {
                seen.insert(nums[end]);
                int distinct = seen.size();
                total += distinct * distinct;
            }
        }
        return total;
    }
};
