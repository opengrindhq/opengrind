#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int subarrayAndXor(vector<int>& nums, int k) {
        int n = nums.size();
        int result = 0;
        for (int bit = 0; bit < 30; bit++) {
            int run = 0;  // how many 1s in a row, in this place, end at the current number
            long long total = 0;
            for (int end = 0; end < n; end++) {
                int x = nums[end];
                if ((x >> bit) & 1) {
                    run++;
                    int counted = min(run, k);  // subarrays ending here whose AND has a 1 in this place
                    total += counted;
                } else {
                    run = 0;
                }
            }
            if (total % 2 == 1) result |= 1 << bit;
        }
        return result;
    }
};
