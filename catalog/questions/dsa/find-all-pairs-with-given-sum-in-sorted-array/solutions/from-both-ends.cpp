#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> findPairsWithSum(vector<int>& nums, int target) {
        vector<vector<int>> result;
        int left = 0, right = (int)nums.size() - 1;
        while (left < right) {
            int total = nums[left] + nums[right];
            if (total < target) {
                left++;
            } else if (total > target) {
                right--;
            } else if (nums[left] == nums[right]) {
                long long count = right - left + 1;
                for (long long p = 0; p < count * (count - 1) / 2; p++) result.push_back({nums[left], nums[right]});
                break;
            } else {
                int a = nums[left], b = nums[right];
                int i = left;
                while (nums[i] == a) i++;
                int j = right;
                while (nums[j] == b) j--;
                long long pairs = (long long)(i - left) * (right - j);
                for (long long p = 0; p < pairs; p++) result.push_back({a, b});
                left = i;
                right = j;
            }
        }
        return result;
    }
};
