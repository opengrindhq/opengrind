#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int firstMissingPositive(vector<int>& nums) {
        int n = nums.size();
        int i = 0;
        while (i < n) {
            int v = nums[i];
            // A value that belongs elsewhere goes to its own index; anything else is left alone.
            if (v >= 1 && v <= n && nums[v - 1] != v) {
                int home = v - 1;
                swap(nums[i], nums[home]);
            } else {
                i++;
            }
        }
        for (int j = 0; j < n; j++) {
            if (nums[j] != j + 1) {
                return j + 1;
            }
        }
        return n + 1;
    }
};
