#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int findLengthOfShortestSubarray(vector<int>& arr) {
        int n = arr.size();
        // The sorted run that reaches the right end starts at r.
        int r = n - 1;
        while (r > 0 && arr[r - 1] <= arr[r]) r--;
        int best = r;  // removing everything before r always works
        for (int left = 0; left < r && (left == 0 || arr[left - 1] <= arr[left]); left++) {
            while (r < n && arr[r] < arr[left]) r++;
            best = min(best, r - left - 1);
        }
        return best;
    }
};
