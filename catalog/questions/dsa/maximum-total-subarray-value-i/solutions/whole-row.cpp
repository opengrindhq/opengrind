#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxTotalValue(vector<int>& nums, int k) {
        long long hi = *max_element(nums.begin(), nums.end());
        long long lo = *min_element(nums.begin(), nums.end());
        return (long long)k * (hi - lo);
    }
};
