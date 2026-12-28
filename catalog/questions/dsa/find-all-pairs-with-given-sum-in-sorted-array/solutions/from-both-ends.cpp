#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> findPairsWithSum(vector<int>& nums, int target) {
        vector<vector<int>> result;
        int left = 0, right = (int)nums.size() - 1;
        while (left < right) {
            int low = nums[left], high = nums[right];
            int total = low + high;
            if (total < target) {
                left++;
            } else if (total > target) {
                right--;
            } else if (low == high) {
                // Sorted, so everything from left to right is one value: any two of them pair up.
                long long count = right - left + 1;
                long long others = count - 1;
                long long pairs = count * others / 2;
                for (long long p = 0; p < pairs; p++) result.push_back({low, high});
                break;
            } else {
                int i = left;
                while (nums[i] == low) i++;
                int j = right;
                while (nums[j] == high) j--;
                // Every copy of low pairs with every copy of high.
                long long lowCount = i - left;
                long long highCount = right - j;
                long long pairs = lowCount * highCount;
                for (long long p = 0; p < pairs; p++) result.push_back({low, high});
                left = i;
                right = j;
            }
        }
        return result;
    }
};
