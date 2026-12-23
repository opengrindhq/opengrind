#include <vector>
using namespace std;

class Solution {
public:
    int numberOfSubarrays(vector<int>& nums, int k) {
        int n = nums.size();
        int count = 0;
        for (int start = 0; start < n; start++) {
            int odd = 0;
            for (int end = start; end < n; end++) {
                odd += nums[end] % 2;  // how many odd numbers the piece from start to end holds
                if (odd == k) {
                    count++;
                } else if (odd > k) {
                    break;
                }
            }
        }
        return count;
    }
};
