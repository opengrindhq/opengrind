#include <vector>
using namespace std;

class Solution {
public:
    int minimumSize(vector<int>& nums, int maxOperations) {
        int limit = 1;
        while (true) {
            // A bag cut into pieces of at most limit balls needs (bag - 1) / limit splits.
            long long needed = 0;
            for (int bag : nums) needed += (bag - 1) / limit;
            if (needed <= maxOperations) return limit;
            limit++;  // by the largest bag no split is needed, which always fits
        }
    }
};
