#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long countTriplets(vector<int>& nums, int target) {
        sort(nums.begin(), nums.end());
        int n = nums.size();
        long long count = 0;
        for (int i = 0; i + 2 < n; i++) {
            int left = i + 1, right = n - 1;
            while (left < right) {
                int partners = right - left;  // every position after left, up to right
                int tripleSum = nums[i] + nums[left] + nums[right];
                if (tripleSum < target) {
                    // Below the target with the largest partner, so below it with every partner.
                    count += partners;
                    left++;
                } else {
                    right--;
                }
            }
        }
        return count;
    }
};
