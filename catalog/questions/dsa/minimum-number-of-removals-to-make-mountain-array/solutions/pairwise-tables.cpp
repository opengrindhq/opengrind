#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumMountainRemovals(vector<int>& nums) {
        int n = nums.size();
        vector<int> up(n, 1);  // the longest strictly rising run that ends at each position
        for (int end = 0; end < n; end++) {
            for (int j = 0; j < end; j++) {
                if (nums[j] < nums[end]) up[end] = max(up[end], up[j] + 1);
            }
        }
        vector<int> down(n, 1);  // the longest strictly falling run that starts at each position
        for (int start = n - 1; start >= 0; start--) {
            for (int j = start + 1; j < n; j++) {
                if (nums[j] < nums[start]) down[start] = max(down[start], down[j] + 1);
            }
        }
        vector<int> kept(n, 0);  // the size of the largest mountain with its top at each position, 0 for none
        int bestKept = 0;
        for (int top = 1; top < n - 1; top++) {
            if (up[top] >= 2 && down[top] >= 2) {
                kept[top] = up[top] + down[top] - 1;  // the top is counted on both sides
                bestKept = max(bestKept, kept[top]);
            }
        }
        return n - bestKept;
    }
};
