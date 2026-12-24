#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int smallestDistancePair(vector<int>& nums, int k) {
        int lo = 0;
        int hi = *max_element(nums.begin(), nums.end()) - *min_element(nums.begin(), nums.end());
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            int pairs = 0;
            for (int i = 0; i < (int)nums.size(); i++)
                for (int j = i + 1; j < (int)nums.size(); j++)
                    if (abs(nums[i] - nums[j]) <= mid) pairs++;
            if (pairs >= k) hi = mid;
            else lo = mid + 1;
        }
        return lo;
    }
};
