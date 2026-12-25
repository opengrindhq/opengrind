#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maximumTripletValue(vector<int>& nums) {
        long long best = 0;
        long long bestDiff = 0;  // largest nums[i] - nums[j] over the pairs seen so far
        long long largest = 0;   // largest number seen so far
        for (int x : nums) {
            long long value = bestDiff * x;       // x as the third number
            best = max(best, value);
            long long diff = largest - x;         // x as the second number
            bestDiff = max(bestDiff, diff);
            largest = max(largest, (long long)x); // x as the first number, for later
        }
        return best;
    }
};
