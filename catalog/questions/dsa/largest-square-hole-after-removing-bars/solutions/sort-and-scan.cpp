#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int largestSquareHole(int n, int m, vector<int>& hBars, vector<int>& vBars) {
        int height = widestGap(hBars);
        int width = widestGap(vBars);
        int side = min(height, width);
        return side * side;
    }

private:
    int widestGap(const vector<int>& bars) {
        vector<int> values = bars;
        sort(values.begin(), values.end());
        int best = 1;  // with nothing taken out, a gap is one cell
        int run = 0;
        for (int i = 0; i < (int)values.size(); i++) {
            int line = values[i];
            if (i > 0 && line == values[i - 1] + 1) {
                run++;  // the next line on the board, so the same gap grows
            } else {
                run = 1;  // a line between them stays, so a new gap starts
            }
            int gap = run + 1;
            best = max(best, gap);
        }
        return best;
    }
};
