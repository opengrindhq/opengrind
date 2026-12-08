#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumDeletions(vector<int>& nums) {
        int n = nums.size();
        int low = min_element(nums.begin(), nums.end()) - nums.begin();
        int high = max_element(nums.begin(), nums.end()) - nums.begin();
        int first = min(low, high);
        int second = max(low, high);
        return min({second + 1, n - first, first + 1 + n - second});
    }
};
