#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minSteps(int n) {
        vector<int> best(n + 1, 0);  // best[i]: fewest steps to show i letters
        for (int i = 2; i <= n; i++) {
            int pastes = i - 1;  // from the single letter: copy once, then paste one letter at a time
            int cost = 1 + pastes;
            int fewest = cost;
            for (int d = 2; d < i; d++) {
                if (i % d == 0) {
                    pastes = i / d - 1;  // from a screen of d letters
                    cost = best[d] + 1 + pastes;
                    fewest = min(fewest, cost);
                }
            }
            best[i] = fewest;
        }
        return best[n];
    }
};
