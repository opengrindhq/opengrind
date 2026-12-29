#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long minOperationsToMakeMedianK(vector<int>& nums, int k) {
        vector<int> s = nums;
        sort(s.begin(), s.end());
        int n = s.size(), m = n / 2;
        bool down = s[m] > k;
        // Going down, places 0 to m must end at k or less. Going up, places m to the end must end at k or more.
        int first = down ? 0 : m, last = down ? m : n - 1;
        long long total = 0;
        for (int i = first; i <= last; i++) {
            int value = s[i];
            // A value already on the right side of k stays where it is.
            int cost = down ? max(0, value - k) : max(0, k - value);
            total += cost;
        }
        return total;
    }
};
