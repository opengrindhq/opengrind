#include <vector>
using namespace std;

class Solution {
public:
    int maxScore(vector<int>& nums) {
        int total = 0;
        for (int x : nums) total += x;
        int n = nums.size();
        int size = n % 2 == 1 ? 1 : 2;  // how many elements stay at the end
        int smallest = 0;
        for (int start = 0; start + size <= n; start++) {
            int end = start + size - 1;
            int block = nums[start];
            if (size == 2) block += nums[end];
            if (start == 0 || block < smallest) smallest = block;
        }
        return total - smallest;
    }
};
