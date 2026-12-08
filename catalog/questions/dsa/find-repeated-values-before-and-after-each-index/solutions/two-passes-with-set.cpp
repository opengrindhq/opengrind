#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> repeatFlags(vector<int>& nums) {
        int n = nums.size();
        string after(n, '0'), before(n, '0');
        unordered_set<int> seen;
        for (int i = n - 1; i >= 0; i--) {
            if (seen.count(nums[i])) after[i] = '1';
            seen.insert(nums[i]);
        }
        seen.clear();
        for (int i = 0; i < n; i++) {
            if (seen.count(nums[i])) before[i] = '1';
            seen.insert(nums[i]);
        }
        return {after, before};
    }
};
