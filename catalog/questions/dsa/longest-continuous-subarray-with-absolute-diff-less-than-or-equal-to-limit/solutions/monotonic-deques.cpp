#include <algorithm>
#include <deque>
#include <vector>
using namespace std;

class Solution {
public:
    int longestSubarray(vector<int>& nums, int limit) {
        deque<int> largest;   // positions whose values fall from front to back
        deque<int> smallest;  // positions whose values rise from front to back
        int left = 0, best = 0;
        for (int right = 0; right < (int)nums.size(); right++) {
            int value = nums[right];
            while (!largest.empty() && nums[largest.back()] <= value) {
                largest.pop_back();  // no larger than value, and it leaves sooner
            }
            largest.push_back(right);
            while (!smallest.empty() && nums[smallest.back()] >= value) {
                smallest.pop_back();  // no smaller than value, and it leaves sooner
            }
            smallest.push_back(right);
            int high = nums[largest.front()], low = nums[smallest.front()];
            int spread = high - low;
            while (spread > limit) {
                int gone = left;  // the leftmost value leaves the run
                left++;
                if (largest.front() == gone) {
                    largest.pop_front();
                }
                if (smallest.front() == gone) {
                    smallest.pop_front();
                }
                high = nums[largest.front()];
                low = nums[smallest.front()];
                spread = high - low;
            }
            int length = right - left + 1;
            best = max(best, length);
        }
        return best;
    }
};
