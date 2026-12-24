#include <vector>

using namespace std;

class Solution {
public:
    int minKBitFlips(vector<int>& nums, int k) {
        int n = nums.size();
        vector<int> flipped(n, 0);
        int activeFlips = 0;
        int ans = 0;
        for (int i = 0; i < n; i++) {
            if (i >= k) {
                activeFlips ^= flipped[i - k];
            }
            int current = nums[i] ^ activeFlips;
            if (current == 0) {
                if (i + k > n) {
                    return -1;
                }
                flipped[i] = 1;
                activeFlips ^= 1;
                ans++;
            }
        }
        return ans;
    }
};
