#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxRemainingSum(vector<int>& arr, int k) {
        int n = (int)arr.size();
        // Whatever is removed, the elements that stay form one block of this length.
        int keep = n - k;
        long long window = 0;
        for (int i = 0; i < keep; i++) window += arr[i];
        long long best = window;
        for (int start = 1; start <= k; start++) {
            // The block moves one place right, to cover start..end.
            int end = start + keep - 1;
            int entering = arr[end];
            int leaving = arr[start - 1];
            window += entering - leaving;
            best = max(best, window);
        }
        return best;
    }
};
