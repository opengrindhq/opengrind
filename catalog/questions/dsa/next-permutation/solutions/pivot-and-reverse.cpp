#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    void nextPermutation(vector<int>& nums) {
        int last = (int)nums.size() - 1;
        int tail = last;  // everything from tail on never rises: its largest order
        int i = tail - 1;
        while (i >= 0 && nums[i] >= nums[tail]) {
            tail = i;
            i--;
        }
        if (i >= 0) {
            int j = last;
            while (nums[j] <= nums[i]) {
                j--;
            }
            swap(nums[i], nums[j]);
        }
        int lo = tail, hi = last;
        while (lo < hi) {
            swap(nums[lo], nums[hi]);
            lo++;
            hi--;
        }
    }
};
