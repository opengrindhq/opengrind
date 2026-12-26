#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumScore(vector<int>& nums, int k) {
        int n = (int)nums.size();
        int left = k, right = k;
        long long low = nums[k];
        long long best = low;
        while (left > 0 || right < n - 1) {
            // A missing neighbour counts as smaller than any value, so the other side is taken.
            int leftValue = left > 0 ? nums[left - 1] : -1;
            int rightValue = right < n - 1 ? nums[right + 1] : -1;
            if (leftValue >= rightValue) {
                left--;
                low = min(low, (long long)nums[left]);
            } else {
                right++;
                low = min(low, (long long)nums[right]);
            }
            long long width = right - left + 1;
            long long score = low * width;
            best = max(best, score);
        }
        return (int)best;
    }
};
