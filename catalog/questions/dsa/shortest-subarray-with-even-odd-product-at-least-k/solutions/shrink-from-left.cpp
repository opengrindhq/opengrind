#include <vector>
using namespace std;

class Solution {
public:
    int shortestEvenOddProduct(vector<int>& nums, int k) {
        int n = nums.size();
        int best = -1;
        long long evens = 0;
        long long odds = 0;
        int right = 0;
        long long score = 0;
        for (int left = 0; left < n; left++) {
            while (right < n && score < k) {
                int value = nums[right];
                if (value % 2 == 0) {
                    evens++;
                } else {
                    odds++;
                }
                right++;
                score = evens * odds;
            }
            if (score < k) {
                break;
            }
            int length = right - left;
            if (best == -1 || length < best) {
                best = length;
            }
            int dropped = nums[left];
            if (dropped % 2 == 0) {
                evens--;
            } else {
                odds--;
            }
            score = evens * odds;
        }
        return best;
    }
};
