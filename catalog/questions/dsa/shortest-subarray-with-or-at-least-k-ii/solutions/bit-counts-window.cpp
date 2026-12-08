#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumSubarrayLength(vector<int>& nums, int k) {
        int n = (int)nums.size();
        int bitCount[31] = {0};
        auto windowOr = [&]() {
            int value = 0;
            for (int b = 0; b < 31; b++) {
                if (bitCount[b] > 0) {
                    value |= 1 << b;
                }
            }
            return value;
        };
        int best = -1, left = 0;
        for (int right = 0; right < n; right++) {
            for (int b = 0; b < 31; b++) {
                if (nums[right] >> b & 1) {
                    bitCount[b]++;
                }
            }
            while (left <= right && windowOr() >= k) {
                int length = right - left + 1;
                if (best == -1 || length < best) {
                    best = length;
                }
                for (int b = 0; b < 31; b++) {
                    if (nums[left] >> b & 1) {
                        bitCount[b]--;
                    }
                }
                left++;
            }
        }
        return best;
    }
};
