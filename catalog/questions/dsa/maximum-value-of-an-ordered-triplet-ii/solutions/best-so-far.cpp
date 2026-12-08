#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maximumTripletValue(vector<int>& nums) {
        long long best = 0, bestDiff = 0, largest = 0;
        for (int x : nums) {
            best = max(best, bestDiff * x);
            bestDiff = max(bestDiff, largest - x);
            largest = max(largest, (long long)x);
        }
        return best;
    }
};
