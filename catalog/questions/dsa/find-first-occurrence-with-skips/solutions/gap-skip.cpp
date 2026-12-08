#include <vector>
using namespace std;

class Solution {
public:
    int findFirst(vector<int>& heights, int k, int h) {
        int n = heights.size();
        int i = 0;
        while (i < n) {
            long long gap = (long long)heights[i] - h;
            if (gap < 0) gap = -gap;
            if (gap == 0) return i;
            // Reaching h takes at least ceil(gap / k) steps, so the positions in between can't hold it.
            i += (int)((gap + k - 1) / k);
        }
        return -1;
    }
};
