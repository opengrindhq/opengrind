#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int frogRiverCross(vector<int>& leaves, int target) {
        int latest = 0;
        for (int position = 1; position <= target; position++) {
            int first = -1;  // the second the first leaf lands on this position
            for (int second = 0; second < (int)leaves.size(); second++) {
                if (leaves[second] == position) {
                    first = second;
                    break;
                }
            }
            if (first == -1) return -1;
            latest = max(latest, first);
        }
        return latest;
    }
};
