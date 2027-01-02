#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maximumTotalCost(vector<int>& nums) {
        long long bestEven = 0;            // best head start among the even cuts
        long long bestOdd = -(1LL << 60);  // no odd cut yet
        long long alt = 0;                 // running sum with signs + - + - from index 0
        long long best = 0;
        for (size_t i = 0; i < nums.size(); i++) {
            alt += i % 2 == 0 ? (long long)nums[i] : -(long long)nums[i];
            long long fromEven = alt + bestEven;
            long long fromOdd = bestOdd - alt;
            best = max(fromEven, fromOdd);
            size_t cut = i + 1;
            if (cut % 2 == 0) {
                long long headStart = best - alt;
                bestEven = max(bestEven, headStart);
            } else {
                long long headStart = best + alt;
                bestOdd = max(bestOdd, headStart);
            }
        }
        return best;
    }
};
