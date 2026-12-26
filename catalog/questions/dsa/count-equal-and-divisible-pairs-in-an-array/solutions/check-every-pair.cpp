#include <vector>
using namespace std;

class Solution {
public:
    int countPairs(vector<int>& nums, int k) {
        int n = nums.size(), count = 0;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                int product = i * j;
                int remainder = product % k;
                bool passes = nums[i] == nums[j] && remainder == 0;
                if (passes) count++;
            }
        }
        return count;
    }
};
