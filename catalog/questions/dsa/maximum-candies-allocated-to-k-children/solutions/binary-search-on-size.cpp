#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumCandies(vector<int>& candies, long long k) {
        long long lo = 0, hi = *max_element(candies.begin(), candies.end());  // lo is 0 (no size works yet) or a size that works
        while (lo < hi) {
            long long mid = (lo + hi + 1) / 2;  // rounded up, so mid is always above lo
            long long shares = 0;
            for (int c : candies) shares += c / mid;
            if (shares >= k) {
                lo = mid;  // mid works; it may still be the largest, but no smaller size is
            } else {
                hi = mid - 1;  // mid gives too few, so every larger size does too
            }
        }
        return (int)lo;
    }
};
