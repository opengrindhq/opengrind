#include <algorithm>
#include <vector>

using namespace std;

class Solution {
public:
    int maximumSum(vector<int>& arr) {
        // A value far below any possible sum, so adding a value to it never looks like a real total.
        const long long NONE = -1000000000000000000LL;
        long long keep = arr[0];  // best sum of a part ending here, with nothing deleted
        long long skip = NONE;    // best sum of a part ending here, with one element deleted
        long long best = arr[0];
        for (size_t i = 1; i < arr.size(); i++) {
            long long x = arr[i];
            long long longerSkip = skip + x;  // the deletion came earlier, so x joins that part
            long long longerKeep = keep + x;  // nothing is deleted, and x joins that part
            // Deleting x leaves the best part that ended just before it.
            skip = max(longerSkip, keep);
            keep = max(longerKeep, x);
            best = max(best, max(keep, skip));
        }
        return (int)best;
    }
};
