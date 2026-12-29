#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minMaxGame(vector<int>& nums) {
        int pairs = nums.size();
        while (pairs > 1) {
            pairs /= 2;
            for (int i = 0; i < pairs; i++) {
                int left = nums[2 * i], right = nums[2 * i + 1];
                int parity = i % 2;
                nums[i] = parity == 0 ? min(left, right) : max(left, right);
            }
        }
        return nums[0];
    }
};
