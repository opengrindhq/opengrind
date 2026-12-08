#include <vector>
using namespace std;

class Solution {
public:
    int frogRiverCross(vector<int>& leaves, int target) {
        vector<bool> covered(target + 1, false);
        int remaining = target;
        for (int second = 0; second < (int)leaves.size(); second++) {
            int position = leaves[second];
            if (position >= 1 && position <= target && !covered[position]) {
                covered[position] = true;
                remaining--;
                if (remaining == 0) return second;
            }
        }
        return -1;
    }
};
