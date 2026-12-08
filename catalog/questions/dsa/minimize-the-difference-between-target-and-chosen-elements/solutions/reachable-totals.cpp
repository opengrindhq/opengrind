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
        bitset<MAX_TOTAL + 1> reachable;
        reachable[0] = 1;
        for (const vector<int>& row : mat) {
            bitset<MAX_TOTAL + 1> next;
            for (int value : row) {
                next |= reachable << value;
            }
            reachable = next;
        }
        int best = INT_MAX;
        for (int total = 0; total <= MAX_TOTAL; total++) {
            if (reachable[total]) {
                best = min(best, abs(target - total));
            }
        }
        return best;
    }
};
