#include <vector>
using namespace std;

class Solution {
public:
    int getMaximumConsecutive(vector<int>& coins) {
        int total = 0;
        for (int c : coins) total += c;
        vector<bool> can(total + 1, false);
        can[0] = true;  // the empty choice
        for (int c : coins) {
            // Go down from the total so each coin is used at most once.
            for (int s = total; s >= c; s--) {
                if (!can[s] && can[s - c]) can[s] = true;
            }
        }
        int m = 0;
        while (m <= total && can[m]) m++;
        return m;
    }
};
