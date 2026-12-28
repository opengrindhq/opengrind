#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumDeletions(vector<int>& nums) {
        int n = nums.size();
        // Positions of the smallest and the largest value so far.
        int low = 0;
        int high = 0;
        for (int i = 1; i < n; i++) {
            if (nums[i] < nums[low]) low = i;
            if (nums[i] > nums[high]) high = i;
        }
        int first = min(low, high);
        int second = max(low, high);
        int fromFront = second + 1;
        int fromBack = n - first;
        int oneEachEnd = (first + 1) + (n - second);
        int fewest = min({fromFront, fromBack, oneEachEnd});
        return fewest;
    }
};
