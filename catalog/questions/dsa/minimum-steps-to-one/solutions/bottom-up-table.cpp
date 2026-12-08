#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minSteps(int n) {
        vector<int> best(n + 1, 0);
        for (int v = 2; v <= n; v++) {
            int here = best[v - 1] + 1;
            if (v % 2 == 0) here = min(here, best[v / 2] + 1);
            if (v % 3 == 0) here = min(here, best[v / 3] + 1);
            best[v] = here;
        }
        return best[n];
    }
};
