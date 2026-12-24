#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int racecar(int target) {
        vector<int> best(target + 1, 0);  // best[i]: instructions in the shortest program for distance i
        for (int i = 1; i <= target; i++) {
            int k = 0;
            while ((1 << k) <= i) k++;
            int spot = (1 << k) - 1;  // k accelerations stop here, at i or just past it
            int rest = spot - i;
            if (rest == 0) {
                best[i] = k;
                continue;
            }
            // Overshoot: k A's to spot, one R, then drive back the rest.
            int used = k + 1;
            int cost = used + best[rest];
            best[i] = cost;
            // Stop short: k - 1 A's, R, j A's backward, R, then drive on for the rest.
            for (int j = 0; j < k - 1; j++) {
                int land = (1 << (k - 1)) - 1;
                int back = (1 << j) - 1;
                spot = land - back;
                rest = i - spot;
                used = (k - 1) + 1 + j + 1;
                cost = used + best[rest];
                best[i] = min(best[i], cost);
            }
        }
        return best[target];
    }
};
