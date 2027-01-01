#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> distinctDifferenceArray(vector<int>& nums) {
        int n = nums.size();
        vector<int> diff(n);
        for (int i = 0; i < n; i++) {
            // The left part is nums[0..i]; the right part is everything after index i.
            unordered_set<int> prefix(nums.begin(), nums.begin() + i + 1);
            unordered_set<int> tail(nums.begin() + i + 1, nums.end());
            int left = prefix.size();
            int right = tail.size();
            int entry = left - right;
            diff[i] = entry;
        }
        return diff;
    }
};
