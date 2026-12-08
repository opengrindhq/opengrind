#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumCandies(vector<int>& candies, long long k) {
        long long lo = 0, hi = *max_element(candies.begin(), candies.end());
        while (lo < hi) {
            long long mid = (lo + hi + 1) / 2;
            long long piles = 0;
            for (int c : candies) piles += c / mid;
            if (piles >= k) lo = mid;
            else hi = mid - 1;
        }
        return (int)lo;
    }
};
