#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(vector<int>& nums, int x, int y) {
        int gap = x - y;  // what a pick takes on top of the y every number loses
        auto enough = [&](long long k) {
            long long picks = 0;
            for (int v : nums) {
                long long rem = v - k * y;
                if (rem > 0) {
                    picks += (rem + gap - 1) / gap;  // round up: a leftover of 1 still costs a pick
                    if (picks > k) return false;
                }
            }
            return true;
        };
        long long lo = 0, hi = 0;
        for (int v : nums) hi += v;  // a pick takes at least 1, so this many operations always work
        while (lo < hi) {
            long long mid = (lo + hi) / 2;
            if (enough(mid)) hi = mid;  // every larger count works too; mid may still be the smallest
            else lo = mid + 1;  // every smaller count fails too
        }
        return (int)lo;
    }
};
