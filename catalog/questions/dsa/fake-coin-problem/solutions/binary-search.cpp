#include <vector>
using namespace std;

class Solution {
public:
    int findFakeCoin(vector<int>& prefixSums) {
        int lo = 0, hi = (int)prefixSums.size() - 1;
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            int total = prefixSums[mid];
            if (total == mid) hi = mid;
            else lo = mid + 1;
        }
        return lo;
    }
};
