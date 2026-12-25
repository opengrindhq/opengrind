#include <vector>
using namespace std;

class Solution {
public:
    int minimumSize(vector<int>& nums, int maxOperations) {
        // The largest bag as the limit needs no split, so some limit always fits.
        for (int limit = 1; ; limit++) {
            // A bag cut into pieces of at most limit balls needs (bag - 1) / limit splits.
            long long needed = 0;
            for (int bag : nums) needed += (bag - 1) / limit;
            if (needed <= maxOperations) return limit;
        }
    }
};
