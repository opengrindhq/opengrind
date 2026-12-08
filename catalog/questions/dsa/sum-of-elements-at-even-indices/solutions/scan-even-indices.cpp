#include <vector>
using namespace std;

class Solution {
public:
    int sumEvenIndices(vector<int>& nums) {
        int total = 0;
        for (size_t i = 0; i < nums.size(); i += 2) total += nums[i];
        return total;
    }
};
