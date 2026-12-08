#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> maximumEvenSplit(long long finalSum) {
        vector<long long> parts;
        if (finalSum % 2 != 0) return parts;
        long long even = 2, remaining = finalSum;
        // Take the next even number while the rest stays bigger than it; the last part takes whatever is left.
        while (remaining > 2 * even) {
            parts.push_back(even);
            remaining -= even;
            even += 2;
        }
        parts.push_back(remaining);
        return parts;
    }
};
