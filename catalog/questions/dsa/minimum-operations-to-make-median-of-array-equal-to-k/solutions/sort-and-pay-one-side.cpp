#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long minOperationsToMakeMedianK(vector<int>& nums, int k) {
        vector<int> s = nums;
        sort(s.begin(), s.end());
        int n = s.size(), m = n / 2;
        // The median is s[m]. Only the side of it that is on the wrong side of k has to move.
        long long total = 0;
        if (s[m] > k) {
            for (int i = 0; i <= m; i++) total += max(0, s[i] - k);
        } else if (s[m] < k) {
            for (int i = m; i < n; i++) total += max(0, k - s[i]);
        }
        return total;
    }
};
