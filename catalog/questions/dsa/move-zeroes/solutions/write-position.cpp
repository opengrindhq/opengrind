class Solution {
public:
    void moveZeroes(vector<int>& nums) {
        size_t write = 0;  // the next free place at the front, never past read
        for (size_t read = 0; read < nums.size(); read++) {
            if (nums[read] != 0) {
                nums[write] = nums[read];
                write++;
            }
        }
        for (size_t i = write; i < nums.size(); i++) nums[i] = 0;
    }
};
