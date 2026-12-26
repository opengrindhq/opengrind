#include <vector>
using namespace std;

class Solution {
public:
    int paintWalls(vector<int>& cost, vector<int>& time) {
        int n = cost.size();
        int best = -1;
        for (int chosen = 1; chosen < (1 << n); chosen++) {
            // Bit i of chosen says whether the paid painter takes wall i.
            int paid = 0;
            int covered = 0;
            for (int i = 0; i < n; i++) {
                if ((chosen >> i) & 1) {
                    paid += cost[i];
                    covered += time[i] + 1;
                }
            }
            if (covered >= n && (best == -1 || paid < best)) best = paid;
        }
        return best;
    }
};
