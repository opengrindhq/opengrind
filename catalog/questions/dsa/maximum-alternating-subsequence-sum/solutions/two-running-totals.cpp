#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxAlternatingSum(vector<int>& nums) {
        long long even = 0;             // best score with an even number of picks; the next pick is added
        long long odd = -(1LL << 60);   // best score with an odd number of picks; the next pick is taken away
        for (int x : nums) {
            // Work out both picks from the scores before x, then update.
            long long added = even + x;
            long long subtracted = odd - x;
            even = max(even, subtracted);
            odd = max(odd, added);
        }
        return max(even, odd);
    }
};
