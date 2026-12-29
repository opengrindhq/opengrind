#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minStabs(int n) {
        vector<int> best(n + 1, 0);  // best[h]: fewest stabs from health h to 0
        for (int h = 1; h <= n; h++) {
            int here = best[h - 1] + 1;
            for (int d = 2; d * d <= h; d++) {  // d is the smaller factor, so h / d is the larger
                if (h % d == 0) {
                    int larger = h / d;
                    here = min(here, best[larger] + 1);
                }
            }
            best[h] = here;
        }
        return best[n];
    }
};
