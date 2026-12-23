#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<double> medianSlidingWindow(vector<int>& nums, int k) {
        int n = nums.size();
        vector<double> out;
        int mid = k / 2;
        for (int start = 0; start + k <= n; start++) {
            int end = start + k - 1;  // the window is start..end
            vector<int> window(nums.begin() + start, nums.begin() + end + 1);
            sort(window.begin(), window.end());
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
