#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(vector<int>& nums, int target) {
        long long total = 0;
        for (int v : nums) total += v;
        if (total < target) return -1;
        long long t = target;
        // count[k] is how many copies of 2 to the power k are available, including carried pairs.
        vector<long long> count(65, 0);
        for (int v : nums) count[__builtin_ctz(v)]++;
        int ops = 0;
        for (int bit = 0; (t >> bit) > 0; bit++) {
            bool needed = (t >> bit) & 1;
            if (needed) {
                if (count[bit] == 0) {
                    // Split the nearest bigger power that has a copy, one level at a time.
                    int higher = bit + 1;
                    while (higher < 64 && count[higher] == 0) higher++;
                    if (higher == 64) return -1;
                    int splits = higher - bit;
                    ops += splits;
                    count[higher]--;
                    for (int k = bit + 1; k < higher; k++) count[k]++;
                    count[bit] += 2;
                }
                count[bit]--;
            }
            // Leftover copies of this power pair up into the next one at no cost.
            long long pairs = count[bit] / 2;
            count[bit] -= 2 * pairs;
            count[bit + 1] += pairs;
        }
        return ops;
    }
};
