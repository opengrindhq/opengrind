#include <vector>
using namespace std;

class Solution {
public:
    int minimumOperations(vector<int>& nums) {
        vector<bool> seen(101, false);
        int start = (int)nums.size();
        for (int i = (int)nums.size() - 1; i >= 0; i--) {
            if (seen[nums[i]]) break;
            seen[nums[i]] = true;
            start = i;
        }
        // Every step removes three elements, so round the count of elements to remove up to whole steps.
        return (start + 2) / 3;
    }
};
