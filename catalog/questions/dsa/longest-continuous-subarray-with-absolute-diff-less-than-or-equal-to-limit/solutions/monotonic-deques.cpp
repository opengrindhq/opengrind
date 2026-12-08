#include <algorithm>
#include <deque>
#include <vector>
using namespace std;

class Solution {
public:
    int longestSubarray(vector<int>& nums, int limit) {
        deque<int> largest, smallest;
        int left = 0, best = 0;
        for (int right = 0; right < (int)nums.size(); right++) {
            while (!largest.empty() && nums[largest.back()] <= nums[right]) {
                largest.pop_back();
            }
            largest.push_back(right);
            while (!smallest.empty() && nums[smallest.back()] >= nums[right]) {
                smallest.pop_back();
            }
            smallest.push_back(right);
            while (nums[largest.front()] - nums[smallest.front()] > limit) {
                left++;
                if (largest.front() < left) {
                    largest.pop_front();
                }
                if (smallest.front() < left) {
                    smallest.pop_front();
                }
            }
            best = max(best, right - left + 1);
        }
        return best;
    }
};
