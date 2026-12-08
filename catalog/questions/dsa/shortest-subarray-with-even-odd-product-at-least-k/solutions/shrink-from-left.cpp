#include <vector>
using namespace std;

class Solution {
public:
    int shortestEvenOddProduct(vector<int>& nums, int k) {
        int best = -1;
        long long evens = 0, odds = 0;
        int right = 0, n = nums.size();
        for (int left = 0; left < n; left++) {
            while (right < n && evens * odds < k) {
                if (nums[right] % 2 == 0) evens++; else odds++;
                right++;
            }
            if (evens * odds < k) break;
            if (best == -1 || right - left < best) best = right - left;
            if (nums[left] % 2 == 0) evens--; else odds--;
        }
        return best;
    }
};
