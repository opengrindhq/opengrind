#include <deque>
#include <vector>
using namespace std;

class Solution {
public:
    long long continuousSubarrays(vector<int>& nums) {
        deque<int> highs;  // positions whose values fall from front to back
        deque<int> lows;   // positions whose values rise from front to back
        int left = 0;
        long long total = 0;
        for (int right = 0; right < (int)nums.size(); right++) {
            int value = nums[right];
            while (!highs.empty() && nums[highs.back()] <= value) {
                highs.pop_back();  // no larger than value, and it leaves sooner
            }
            highs.push_back(right);
            while (!lows.empty() && nums[lows.back()] >= value) {
                lows.pop_back();  // no smaller than value, and it leaves sooner
            }
            lows.push_back(right);
            int high = nums[highs.front()], low = nums[lows.front()];
            int span = high - low;
            while (span > 2) {
                int gone = left;  // the leftmost value leaves the window
                left++;
                if (highs.front() == gone) {
                    highs.pop_front();
                }
                if (lows.front() == gone) {
                    lows.pop_front();
                }
                high = nums[highs.front()];
                low = nums[lows.front()];
                span = high - low;
            }
            int count = right - left + 1;  // the runs that end at right
            total += count;
        }
        return total;
    }
};
