#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int countKDifference(vector<int>& nums, int k) {
        int n = nums.size();
        int pairs = 0;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                int gap = abs(nums[i] - nums[j]);
                if (gap == k) pairs++;
            }
        }
        return pairs;
    }
};
