class Solution {
public:
    void moveZeroes(vector<int>& nums) {
        // After each walk, the place at last is settled.
        for (int last = (int)nums.size() - 1; last > 0; last--) {
            for (int i = 0; i < last; i++) {
                int right = i + 1;
                if (nums[i] == 0 && nums[right] != 0) swap(nums[i], nums[right]);
            }
        }
    }
};
