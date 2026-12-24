#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    bool containsNearbyAlmostDuplicate(vector<int>& nums, int indexDiff, int valueDiff) {
        long long width = (long long)valueDiff + 1;
        auto bucketOf = [width](long long value) {
            long long q = value / width;
            if (value % width < 0) q--;
            return q;
        };
        unordered_map<long long, long long> buckets;
        for (int i = 0; i < (int)nums.size(); i++) {
            long long x = nums[i];
            long long b = bucketOf(x);
            if (buckets.count(b)) return true;
            long long below = b - 1, above = b + 1;
            if (buckets.count(below)) {
                long long keptBelow = buckets[below];
                long long gapBelow = x - keptBelow;
                if (gapBelow <= valueDiff) return true;
            }
            if (buckets.count(above)) {
                long long keptAbove = buckets[above];
                long long gapAbove = keptAbove - x;
                if (gapAbove <= valueDiff) return true;
            }
            buckets[b] = x;
            if (i >= indexDiff) {
                long long old = nums[i - indexDiff];
                long long oldBucket = bucketOf(old);
                buckets.erase(oldBucket);
            }
        }
        return false;
    }
};
