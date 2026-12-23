#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    void sortColors(vector<int>& nums) {
        int n = (int)nums.size();
        for (int i = 0; i < n; i++) {
            int smallest = i;
            for (int j = i + 1; j < n; j++) {
                if (nums[j] < nums[smallest]) {
                    smallest = j;
                }
            }
            swap(nums[i], nums[smallest]);
        }
    }
};
