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
                int value = arr[j];
                lo = min(lo, value);
                hi = max(hi, value);
                int places = hi - lo + 1;
                int length = j - i + 1;
                if (places == length) best = max(best, length);
            }
        }
        return best;
    }
};
