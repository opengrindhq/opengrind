#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxRemainingSum(vector<int>& arr, int k) {
        int n = (int)arr.size();
        int keep = n - k;
        long long best = 0;
        for (int fromFront = 0; fromFront <= k; fromFront++) {
            int fromBack = k - fromFront;
            int firstBack = fromFront + keep;  // the first element removed from the back
            long long total = 0;
            for (int i = fromFront; i < firstBack; i++) total += arr[i];
            best = max(best, total);
        }
        return best;
    }
};
