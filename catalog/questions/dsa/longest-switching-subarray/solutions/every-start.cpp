#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int longestSwitchingSubarray(vector<int>& arr) {
        int n = arr.size();
        int best = 0;
        for (int start = 0; start < n; start++) {
            int end = start;
            while (end + 1 < n && (end + 1 - start < 2 || arr[end + 1] == arr[end - 1])) {
                end++;
            }
            int length = end - start + 1;
            best = max(best, length);
        }
        return best;
    }
};
