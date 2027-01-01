#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countBowlSubarrays(vector<int>& nums) {
        int n = nums.size();
        int count = 0;
        for (int left = 0; left < n - 2; left++) {
            int inside = nums[left + 1];  // the tallest wall strictly between the two ends
            for (int right = left + 2; right < n; right++) {
                inside = max(inside, nums[right - 1]);
                if (inside < nums[left] && inside < nums[right]) count++;
            }
        }
        return count;
    }
};
