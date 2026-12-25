#include <algorithm>
#include <vector>

using namespace std;

class Solution {
public:
    long long largestPerimeter(vector<int>& nums) {
        sort(nums.begin(), nums.end());
        long long running_sum = 0;
        long long best = -1;
        for (int x : nums) {
            if (running_sum > x) {
                best = running_sum + x;
            }
            running_sum += x;
        }
        return best;
    }
};
