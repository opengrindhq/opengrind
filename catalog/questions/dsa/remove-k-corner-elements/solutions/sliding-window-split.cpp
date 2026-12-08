#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxRemainingSum(vector<int>& arr, int k) {
        int keep = (int)arr.size() - k;
        long long window = 0;
        for (int i = 0; i < keep; i++) window += arr[i];
        long long best = window;
        for (int a = 1; a <= k; a++) {
            window += arr[a + keep - 1] - arr[a - 1];
            best = max(best, window);
        }
        return best;
    }
};
