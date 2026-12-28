#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxPackedWeight(vector<int>& arr, int w1, int w2) {
        vector<vector<bool>> reach(w1 + 1, vector<bool>(w2 + 1, false));
        reach[0][0] = true;
        for (int x : arr) {
            for (int a = w1; a >= 0; a--) {
                for (int b = w2; b >= 0; b--) {
                    if ((a >= x && reach[a - x][b]) || (b >= x && reach[a][b - x])) {
                        reach[a][b] = true;
                    }
                }
            }
        }
        int best = 0;
        for (int first = 0; first <= w1; first++) {
            for (int second = 0; second <= w2; second++) {
                if (reach[first][second]) best = max(best, first + second);
            }
        }
        return best;
    }
};
