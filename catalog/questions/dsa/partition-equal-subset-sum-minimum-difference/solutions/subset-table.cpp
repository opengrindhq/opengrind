#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int minSubsetDifference(vector<int>& arr) {
        int total = 0;
        for (int x : arr) total += x;
        vector<bool> can(total + 1, false);
        can[0] = true;
        for (int x : arr) {
            for (int s = total; s >= x; s--) {
                if (can[s - x]) can[s] = true;
            }
        }
        int best = total;
        for (int s = 0; s <= total / 2; s++) {
            if (can[s]) best = min(best, total - 2 * s);
        }
        return best;
    }
};
