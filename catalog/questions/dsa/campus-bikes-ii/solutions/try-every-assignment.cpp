#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
    int n = 0, m = 0, best = -1;
    vector<bool> used;

    void place(vector<vector<int>>& workers, vector<vector<int>>& bikes, int k, int total) {
        if (k == n) {
            if (best < 0 || total < best) best = total;
            return;
        }
        int wx = workers[k][0], wy = workers[k][1];
        for (int j = 0; j < m; j++) {
            if (!used[j]) {
                used[j] = true;
                int distance = abs(wx - bikes[j][0]) + abs(wy - bikes[j][1]);
                int reached = total + distance;
                place(workers, bikes, k + 1, reached);
                used[j] = false;
            }
        }
    }

public:
    int minTotalDistance(vector<vector<int>>& workers, vector<vector<int>>& bikes) {
        n = workers.size();
        m = bikes.size();
        used.assign(m, false);
        best = -1;
        place(workers, bikes, 0, 0);
        return best;
    }
};
