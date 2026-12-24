#include <vector>
using namespace std;

class Solution {
public:
    bool makesquare(vector<int>& matchsticks) {
        int n = matchsticks.size();
        long long total = 0;
        for (int m : matchsticks) {
            total += m;
        }
        if (total % 4 != 0) {
            return false;
        }
        long long side = total / 4;
        int full = 1 << n;
        // sums[group] is the total length of the sticks in the group.
        vector<long long> sums(full, 0);
        for (int group = 1; group < full; group++) {
            sums[group] = sums[group & (group - 1)] + matchsticks[__builtin_ctz(group)];
        }
        // reach[group]: these sticks can be laid on the sides in some order, none overfilled.
        vector<bool> reach(full, false);
        reach[0] = true;
        for (int group = 0; group < full; group++) {
            if (!reach[group]) {
                continue;
            }
            long long filled = sums[group] % side; // what the current side holds
            long long room = side - filled;
            for (int i = 0; i < n; i++) {
                int bit = 1 << i;
                if (!(group & bit) && matchsticks[i] <= room) {
                    reach[group | bit] = true;
                }
            }
        }
        return reach[full - 1];
    }
};
