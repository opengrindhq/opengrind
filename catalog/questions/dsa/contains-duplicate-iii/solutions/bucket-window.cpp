#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    bool containsNearbyAlmostDuplicate(vector<int>& nums, int indexDiff, int valueDiff) {
        long long width = (long long)valueDiff + 1;
        auto bucketOf = [width](long long x) {
            long long q = x / width;
            if (x % width < 0) q--;
            return q;
        };
        unordered_map<long long, long long> buckets;
        for (int i = 0; i < (int)nums.size(); i++) {
            long long x = nums[i];
            long long b = bucketOf(x);
            if (buckets.count(b)) return true;
            if (buckets.count(b - 1) && x - buckets[b - 1] <= valueDiff) return true;
            if (buckets.count(b + 1) && buckets[b + 1] - x <= valueDiff) return true;
            buckets[b] = x;
            if (i >= indexDiff) buckets.erase(bucketOf(nums[i - indexDiff]));
        }
        return false;
    }
};
