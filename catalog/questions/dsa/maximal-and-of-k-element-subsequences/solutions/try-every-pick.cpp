#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maxAndCount(vector<int>& nums, int k) {
        const long long MOD = 1000000007LL;
        int n = nums.size();
        int best = -1;  // below any AND, so the first pick always takes over
        long long count = 0;
        vector<int> pick(k);  // k positions, in rising order
        for (int i = 0; i < k; i++) pick[i] = i;
        while (true) {
            int value = nums[pick[0]];
            for (int p : pick) value &= nums[p];
            if (value > best) {
                best = value;
                count = 1;
            } else if (value == best) {
                count++;
            }
            // The next pick: move the last position that still has room, and pack the rest after it.
            int i = k - 1;
            while (i >= 0 && pick[i] == n - k + i) i--;
            if (i < 0) break;
            pick[i]++;
            for (int j = i + 1; j < k; j++) pick[j] = pick[j - 1] + 1;
        }
        return {best, (int)(count % MOD)};
    }
};
