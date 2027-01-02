#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int maxPartitionValue(vector<int>& nums, int k) {
        int n = nums.size();
        int best = INT_MIN;
        // Each cut is the position where a new part starts.
        vector<int> cuts;
        for (int c = 1; c < k; c++) cuts.push_back(c);
        while (true) {
            int together = 0;
            for (int p = 0; p < k; p++) {
                int a = p == 0 ? 0 : cuts[p - 1];
                int b = p == k - 1 ? n : cuts[p];
                int lo = nums[a], hi = nums[a], total = 0;
                for (int i = a; i < b; i++) {
                    total += nums[i];
                    lo = min(lo, nums[i]);
                    hi = max(hi, nums[i]);
                }
                together += total - lo + hi;
            }
            best = max(best, together);
            // Move the last cut that still has room, and pack the cuts after it right behind it.
            int c = k - 2;
            while (c >= 0 && cuts[c] == n - k + 1 + c) c--;
            if (c < 0) return best;
            cuts[c]++;
            for (int d = c + 1; d < k - 1; d++) cuts[d] = cuts[d - 1] + 1;
        }
    }
};
