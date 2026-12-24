#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minMoves(vector<int>& nums) {
        int lowest = nums[0];
        long long total = nums[0];
        for (int i = 1; i < (int)nums.size(); i++) {
            lowest = min(lowest, nums[i]);
            total += nums[i];
        }
        // what the total would be with every element at the smallest value
        long long base = (long long)nums.size() * lowest;
        long long moves = total - base;
        return (int)moves;
    }
};
