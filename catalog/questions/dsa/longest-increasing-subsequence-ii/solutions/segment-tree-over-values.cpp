#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int lengthOfLIS(vector<int>& nums, int k) {
        const int size = 1 << 17;  // leaves cover the values 0 to 131071, enough for 1 to 100000
        vector<int> tree(2 * size, 0);  // tree[node] is the best length stored in its range of values
        int best = 0;
        for (int v : nums) {
            // Best length ending at a value from v - k up to v - 1 (half-open range [lo, hi)).
            int lo = max(v - k, 0) + size, hi = v + size;
            int found = 0;
            while (lo < hi) {
                if (lo & 1) found = max(found, tree[lo++]);
                if (hi & 1) found = max(found, tree[--hi]);
                lo >>= 1;
                hi >>= 1;
            }
            int length = found + 1;
            best = max(best, length);
            for (int pos = v + size; pos && tree[pos] < length; pos >>= 1) tree[pos] = length;
        }
        return best;
    }
};
