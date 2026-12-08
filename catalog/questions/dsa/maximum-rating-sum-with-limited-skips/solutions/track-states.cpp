#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxRatingSum(vector<int>& ratings) {
        const long long NEG = -1000000000000LL;
        long long taken = 0, skipped = NEG;
        for (int r : ratings) {
            long long next = max(taken, skipped) + r;
            skipped = taken;
            taken = next;
        }
        return (int)max(taken, skipped);
    }
};
