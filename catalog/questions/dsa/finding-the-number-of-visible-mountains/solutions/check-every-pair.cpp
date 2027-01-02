#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int visibleMountains(vector<vector<int>>& peaks) {
        int n = peaks.size(), visible = 0;
        for (int i = 0; i < n; i++) {
            int x = peaks[i][0], y = peaks[i][1];
            int cover = -1;  // the position of the first mountain found that hides this one
            for (int j = 0; j < n; j++) {
                int px = peaks[j][0], py = peaks[j][1];
                int slope = py - abs(x - px);  // how high mountain j is right at x
                if (j != i && y <= slope) {
                    cover = j;
                    break;
                }
            }
            if (cover == -1) visible++;
        }
        return visible;
    }
};
