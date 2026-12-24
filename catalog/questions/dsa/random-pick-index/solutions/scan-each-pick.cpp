#include <random>
#include <vector>
using namespace std;

class Solution {
    vector<int> nums;
    mt19937 gen{random_device{}()};

public:
    Solution(vector<int>& nums) : nums(nums) {}

    int pick(int target) {
        int answer = -1;
        int seen = 0;
        for (int i = 0; i < (int)nums.size(); i++) {
            int value = nums[i];
            if (value == target) {
                seen++;
                // The newest match takes the answer with chance one over the number of matches seen so far.
                int draw = uniform_int_distribution<int>(1, seen)(gen);
                if (draw == 1) answer = i;
            }
        }
        return answer;
    }
};
