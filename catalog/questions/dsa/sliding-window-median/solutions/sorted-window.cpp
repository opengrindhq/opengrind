#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<double> medianSlidingWindow(vector<int>& nums, int k) {
        int n = nums.size();
        vector<int> window(nums.begin(), nums.begin() + k);
        sort(window.begin(), window.end());
        vector<double> out;
        int mid = k / 2;
        for (int start = 0; start + k <= n; start++) {
            int end = start + k - 1;  // the window is start..end
            if (start > 0) {
                // The window moved one place: take out the number that left, put in the one that entered.
                int gone = nums[start - 1];
                auto drop = lower_bound(window.begin(), window.end(), gone);
                window.erase(drop);
                auto add = lower_bound(window.begin(), window.end(), nums[end]);
                window.insert(add, nums[end]);
            }
            double median;
            if (k % 2 == 1) {
                median = window[mid];
            } else {
                int other = mid - 1;  // an even window has two middles
                median = ((long long)window[other] + window[mid]) / 2.0;
            }
            out.push_back(median);
        }
        return out;
    }
};
