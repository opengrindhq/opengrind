#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int numberOfArrays(vector<int>& differences, int lower, int upper) {
        long long total = 0, low = 0, high = 0;
        for (int step : differences) {
            total += step;
            low = min(low, total);
            high = max(high, total);
        }
        long long ways = (upper - high) - (lower - low) + 1;
        return (int)max(0LL, ways);
    }
};
