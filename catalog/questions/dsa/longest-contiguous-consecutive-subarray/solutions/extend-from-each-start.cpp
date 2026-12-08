#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int longestConsecutiveSubarray(vector<int>& arr) {
        int n = arr.size();
        int best = 0;
        for (int i = 0; i < n; i++) {
            int lo = arr[i], hi = arr[i];
            for (int j = i; j < n; j++) {
                lo = min(lo, arr[j]);
                hi = max(hi, arr[j]);
                if (hi - lo == j - i) best = max(best, j - i + 1);
            }
        }
        return best;
    }
};
