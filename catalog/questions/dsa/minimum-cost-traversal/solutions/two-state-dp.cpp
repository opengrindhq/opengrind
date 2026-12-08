#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minCostTraversal(vector<int>& a, vector<int>& b, int aToB, int bToA) {
        int bestA = a[0], bestB = b[0];
        for (size_t i = 1; i < a.size(); i++) {
            int newA = min(bestA, bestB + bToA) + a[i];
            int newB = min(bestB, bestA + aToB) + b[i];
            bestA = newA;
            bestB = newB;
        }
        return min(bestA, bestB);
    }
};
