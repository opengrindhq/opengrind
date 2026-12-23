#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minSwapsToGroup(vector<int>& data) {
        // Count the 1s inside every placement of the block from scratch.
        int t = 0;
        for (int x : data) t += x;
        int best = t;
        for (int start = 0; start <= (int)data.size() - t; start++) {
            int end = start + t - 1;
            int ones = 0;
            for (int i = start; i <= end; i++) ones += data[i];
            int swaps = t - ones;
            best = min(best, swaps);
        }
        return best;
    }
};
