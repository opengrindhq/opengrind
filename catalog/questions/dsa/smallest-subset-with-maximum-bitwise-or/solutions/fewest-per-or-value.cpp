#include <algorithm>
#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    int minSubsetForMaxOr(vector<int>& arr) {
        int total = 0;
        for (int v : arr) total |= v;
        int size = 1;
        while (size <= total) size <<= 1;
        int inf = (int)arr.size() + 1;
        vector<int> best(size, inf);
        best[0] = 0;
        set<int> distinct(arr.begin(), arr.end());
        for (int v : distinct) {
            if (v == 0) continue;
            vector<int> prev = best;
            for (int mask = 0; mask < size; mask++) {
                int nm = mask | v;
                best[nm] = min(best[nm], prev[mask] + 1);
            }
        }
        return best[total];
    }
};
