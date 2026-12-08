#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long minPickupCost(vector<int>& packages) {
        long long n = packages.size();
        long long fromFront = 0, units = 0;
        for (long long i = 0; i < n; i++) {
            fromFront += (i + 2) * packages[i];
            units += packages[i];
        }
        return min(fromFront, units * (n + 1));
    }
};
