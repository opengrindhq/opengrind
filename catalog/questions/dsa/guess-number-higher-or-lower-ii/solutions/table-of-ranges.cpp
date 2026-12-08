#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int getMoneyAmount(int n) {
        // best[lo][hi] is the least money needed when the number is somewhere from lo to hi.
        vector<vector<int>> best(n + 2, vector<int>(n + 2, 0));
        for (int length = 2; length <= n; length++) {
            for (int lo = 1; lo + length - 1 <= n; lo++) {
                int hi = lo + length - 1;
                int cheapest = INT_MAX;
                for (int x = lo; x <= hi; x++) {
                    int worst = x + max(best[lo][x - 1], best[x + 1][hi]);
                    cheapest = min(cheapest, worst);
                }
                best[lo][hi] = cheapest;
            }
        }
        return best[1][n];
    }
};
