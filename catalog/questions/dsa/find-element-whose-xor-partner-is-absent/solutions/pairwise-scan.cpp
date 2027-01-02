#include <vector>
using namespace std;

class Solution {
public:
    int findUnpaired(vector<int>& nums, int k) {
        int n = (int)nums.size();
        for (int i = 0; i < n; i++) {
            int partner = nums[i] ^ k;
            int j = 0;
            while (j < n && nums[j] != partner) j++;
            if (j == n) return nums[i];
        }
        return -1;
    }
};
