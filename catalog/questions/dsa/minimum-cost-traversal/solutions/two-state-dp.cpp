#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minCostTraversal(vector<int>& a, vector<int>& b, int aToB, int bToA) {
        // bestA is the cheapest total so far that ends on a; bestB the same for b.
        int bestA = a[0], bestB = b[0];
        for (size_t i = 1; i < a.size(); i++) {
            // Work out all four ways in from the old totals, then replace them.
            int stayA = bestA, switchToA = bestB + bToA;
            int stayB = bestB, switchToB = bestA + aToB;
            bestA = min(stayA, switchToA) + a[i];
            bestB = min(stayB, switchToB) + b[i];
        }
        return min(bestA, bestB);
    }
};
