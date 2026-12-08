#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maximumTotalCost(vector<int>& nums) {
        long long bestEven = 0, bestOdd = -(1LL << 60);
        long long alt = 0, best = 0;
        for (size_t i = 0; i < nums.size(); i++) {
            long long altNext = alt + (i % 2 == 0 ? (long long)nums[i] : -(long long)nums[i]);
            best = max(altNext + bestEven, bestOdd - altNext);
            size_t j = i + 1;
            if (j % 2 == 0) bestEven = max(bestEven, best - altNext);
            else bestOdd = max(bestOdd, best + altNext);
            alt = altNext;
        }
        return best;
    }
};
