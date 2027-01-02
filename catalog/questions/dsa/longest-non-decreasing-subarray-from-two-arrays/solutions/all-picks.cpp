#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxNonDecreasingLength(vector<int>& nums1, vector<int>& nums2) {
        int n = nums1.size();
        int best = 0;
        vector<int> picks(n, 0);  // 0 takes nums1[i], 1 takes nums2[i]
        while (true) {
            vector<int> values(n);
            for (int i = 0; i < n; i++) values[i] = picks[i] ? nums2[i] : nums1[i];
            int longest = 1, run = 1;
            for (int i = 1; i < n; i++) {
                run = values[i - 1] <= values[i] ? run + 1 : 1;
                longest = max(longest, run);
            }
            best = max(best, longest);

            // Count up in binary to get the next set of picks.
            int at = n - 1;
            while (at >= 0 && picks[at] == 1) picks[at--] = 0;
            if (at < 0) return best;
            picks[at] = 1;
        }
    }
};
