class Solution {
public:
    void moveZeroes(vector<int>& nums) {
        vector<int> values;
        for (size_t read = 0; read < nums.size(); read++) {
            if (nums[read] != 0) values.push_back(nums[read]);
        }
        while (values.size() < nums.size()) values.push_back(0);
        for (size_t i = 0; i < nums.size(); i++) nums[i] = values[i];
    }
};
