#include <algorithm>
#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    int minSubsetForMaxOr(vector<int>& arr) {
        // OR-ing in one more number never removes a bit, so the largest OR takes every number.
        int total = 0;
        for (int x : arr) total |= x;
        int size = 1;
        while (size <= total) size <<= 1;
        int inf = (int)arr.size() + 1;  // more numbers than there are
        // best[mask] is the fewest numbers whose OR is exactly mask.
        vector<int> best(size, inf);
        best[0] = 0;
        set<int> distinct(arr.begin(), arr.end());
        for (int v : distinct) {
            if (v == 0) continue;
            vector<int> prev = best;
            for (int mask = 0; mask < size; mask++) {
                int joined = mask | v;
                best[joined] = min(best[joined], prev[mask] + 1);
            }
        }
        return best[total];
    }
};
