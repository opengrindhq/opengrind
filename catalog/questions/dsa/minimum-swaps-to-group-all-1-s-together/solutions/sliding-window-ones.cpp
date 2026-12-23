#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minSwapsToGroup(vector<int>& data) {
        // The block is as long as the number of 1s. Each swap brings one 1 into it and sends one 0 out,
        // so a placement costs its count of 0s.
        int t = 0;
        for (int x : data) t += x;
        int ones = 0;
        for (int i = 0; i < t; i++) ones += data[i];
        int best = t - ones;
        for (int end = t; end < (int)data.size(); end++) {
            int start = end - t + 1;
            int entering = data[end];
            int leaving = data[start - 1];
            ones += entering - leaving;
            int swaps = t - ones;
            best = min(best, swaps);
        }
        return best;
    }
};
