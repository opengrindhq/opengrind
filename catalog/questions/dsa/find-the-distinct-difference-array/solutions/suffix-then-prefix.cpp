#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> distinctDifferenceArray(vector<int>& nums) {
        int n = nums.size();
        vector<int> suffix(n + 1, 0);
        unordered_set<int> seen;
        for (int i = n - 1; i >= 0; i--) {
            seen.insert(nums[i]);
            suffix[i] = (int)seen.size();
        }
        vector<int> diff(n);
        unordered_set<int> prefix;
        for (int i = 0; i < n; i++) {
            prefix.insert(nums[i]);
            int left = prefix.size();
            int right = suffix[i + 1];
            int entry = left - right;
            diff[i] = entry;
        }
        return diff;
    }
};
