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
        // Any smaller first value sinks below lower, and any larger one climbs above upper.
        long long lowestFirst = lower - low;
        long long highestFirst = upper - high;
        long long ways = highestFirst - lowestFirst + 1;
        return (int)max(0LL, ways);
    }
};
