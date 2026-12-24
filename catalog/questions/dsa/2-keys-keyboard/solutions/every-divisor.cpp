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
            for (int copied = 2; copied < i; copied++) {
                if (i % copied == 0) {
                    pastes = i / copied - 1;  // from the copied letters
                    cost = best[copied] + 1 + pastes;
                    fewest = min(fewest, cost);
                }
            }
            best[i] = fewest;
        }
        return best[n];
    }
};
