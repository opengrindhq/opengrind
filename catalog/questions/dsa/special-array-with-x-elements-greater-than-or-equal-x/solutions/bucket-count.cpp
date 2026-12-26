#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int specialArray(vector<int>& nums) {
        int n = nums.size();
        vector<int> buckets(n + 1, 0);
        for (int v : nums) {
            int bucket = min(v, n);  // x never goes above n, so a larger value can share the last bucket
            buckets[bucket]++;
        }
        int reached = 0;  // values at least x
        for (int x = n; x >= 0; x--) {
            reached += buckets[x];
            if (reached == x) return x;
        }
        return -1;
    }
};
