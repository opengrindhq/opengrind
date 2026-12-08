#include <deque>
#include <vector>
using namespace std;

class Solution {
public:
    long long continuousSubarrays(vector<int>& nums) {
        deque<int> highs, lows;
        int left = 0;
        long long total = 0;
        for (int right = 0; right < (int)nums.size(); right++) {
            int value = nums[right];
            while (!highs.empty() && nums[highs.back()] <= value) highs.pop_back();
            highs.push_back(right);
            while (!lows.empty() && nums[lows.back()] >= value) lows.pop_back();
            lows.push_back(right);
            while (nums[highs.front()] - nums[lows.front()] > 2) {
                left++;
                if (highs.front() < left) highs.pop_front();
                if (lows.front() < left) lows.pop_front();
            }
            total += right - left + 1;
        }
        return total;
    }
};
