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
        int best = 1;  // with nothing taken out, a gap is one cell
        for (int first : bars) {
            int last = first;
            // Each look reads the whole list to find the next line.
            while (find(bars.begin(), bars.end(), last + 1) != bars.end()) {
                last++;
            }
            int gap = last - first + 2;  // from line first - 1 to line last + 1
            best = max(best, gap);
        }
        return best;
    }
};
