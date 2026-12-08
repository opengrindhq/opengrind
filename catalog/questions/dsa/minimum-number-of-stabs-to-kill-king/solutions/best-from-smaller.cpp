#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minStabs(int n) {
        vector<int> best(n + 1, 0);
        for (int h = 1; h <= n; h++) {
            best[h] = 1 + best[h - 1];
            for (int d = 2; d * d <= h; d++) {
                if (h % d == 0) best[h] = min(best[h], 1 + best[h / d]);
            }
        }
        return best[n];
    }
};
