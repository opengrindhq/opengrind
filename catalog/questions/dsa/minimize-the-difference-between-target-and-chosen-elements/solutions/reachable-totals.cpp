#include <algorithm>
#include <bitset>
#include <climits>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int minimizeTheDifference(vector<vector<int>>& mat, int target) {
        const int MAX_TOTAL = 4900;  // 70 rows, each adding at most 70
        // reachable[t] is set when some choice of one number per row adds up to exactly t.
        bitset<MAX_TOTAL + 1> reachable;
        reachable[0] = 1;
        for (const vector<int>& row : mat) {
            bitset<MAX_TOTAL + 1> nextReachable;
            for (int value : row) {
                bitset<MAX_TOTAL + 1> moved = reachable << value;  // every total so far, with this value added
                nextReachable |= moved;
            }
            reachable = nextReachable;
        }
        int best = INT_MAX;
        for (int total = 0; total <= MAX_TOTAL; total++) {
            if (reachable[total]) {
                int gap = abs(target - total);
                best = min(best, gap);
            }
        }
        return best;
    }
};
