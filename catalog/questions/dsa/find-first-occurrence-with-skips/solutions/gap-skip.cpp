#include <vector>
using namespace std;

class Solution {
public:
    int findFirst(vector<int>& heights, int k, int h) {
        int n = heights.size();
        int i = 0;
        while (i < n) {
            int height = heights[i];
            long long gap = (long long)height - h;
            if (gap < 0) gap = -gap;
            if (gap == 0) return i;
            // Closing the gap takes at least this many moves (gap / k, rounded up),
            // so the positions in between can't hold h.
            int jump = (int)((gap + k - 1) / k);
            i += jump;
        }
        return -1;
    }
};
