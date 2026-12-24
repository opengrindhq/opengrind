#include <algorithm>
#include <functional>
#include <set>
#include <vector>
using namespace std;

class Solution {
    int target = 0;
    vector<int> buckets;

    bool place(const vector<int>& nums, int i) {
        if (i == (int)nums.size()) return true;
        int x = nums[i];
        set<int> tried;
        for (int j = 0; j < (int)buckets.size(); j++) {
            // Buckets with the same sum are interchangeable: try one of each.
            if (buckets[j] + x <= target && !tried.count(buckets[j])) {
                tried.insert(buckets[j]);
                buckets[j] += x;
                if (place(nums, i + 1)) return true;
                buckets[j] -= x;
            }
        }
        return false;
    }

public:
    bool canPartitionKSubsets(vector<int>& nums, int k) {
        int total = 0;
        for (int x : nums) total += x;
        if (total % k != 0) return false;
        target = total / k;
        sort(nums.begin(), nums.end(), greater<int>());
        if (nums[0] > target) return false;
        buckets.assign(k, 0);
        return place(nums, 0);
    }
};
