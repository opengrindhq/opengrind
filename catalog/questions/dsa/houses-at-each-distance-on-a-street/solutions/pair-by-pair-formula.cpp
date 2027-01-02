#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countPairsByDistance(int n, int x, int y) {
        vector<int> counts(n, 0);
        for (int a = 1; a < n; a++) {
            for (int b = a + 1; b <= n; b++) {
                int walk = b - a;
                // The extra street can be crossed from either end.
                int aToX = abs(a - x), yToB = abs(y - b);
                int aToY = abs(a - y), xToB = abs(x - b);
                int xFirst = aToX + 1 + yToB;
                int yFirst = aToY + 1 + xToB;
                int steps = min({walk, xFirst, yFirst});
                // The pair counts twice, once for each order of the two houses.
                counts[steps - 1] += 2;
            }
        }
        return counts;
    }
};
