#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int largestSquareHole(int n, int m, vector<int>& hBars, vector<int>& vBars) {
        auto longestRun = [](vector<int> bars) {
            sort(bars.begin(), bars.end());
            int best = 1, run = 1;
            for (size_t i = 1; i < bars.size(); i++) {
                run = bars[i] == bars[i - 1] + 1 ? run + 1 : 1;
                best = max(best, run);
            }
            return best;
        };
        int side = min(longestRun(hBars), longestRun(vBars)) + 1;
        return side * side;
    }
};
