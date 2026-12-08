#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(vector<int>& nums, int x, int y) {
        auto enough = [&](long long k) {
            long long picks = 0;
            for (int v : nums) {
                long long rem = v - k * y;
                if (rem > 0) {
                    picks += (rem + (x - y) - 1) / (x - y);
                    if (picks > k) return false;
                }
            }
            return true;
        };
        long long lo = 0, hi = 0;
        for (int v : nums) hi += v;
        while (lo < hi) {
            long long mid = (lo + hi) / 2;
            if (enough(mid)) hi = mid;
            else lo = mid + 1;
        }
        return (int)lo;
    }
};
