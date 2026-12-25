#include <vector>
using namespace std;

class Solution {
public:
    int countPairs(vector<int>& nums, int target) {
        int n = (int)nums.size();
        int count = 0;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                int pairSum = nums[i] + nums[j];
                if (pairSum < target) {
                    count++;
                }
            }
        }
        return count;
    }
};
