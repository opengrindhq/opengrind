#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumCardPickup(vector<int>& cards) {
        // Values are at most 10^6, so a direct table of last positions is enough.
        vector<int> lastSeen(1000001, -1);
        int best = -1;
        for (int j = 0; j < (int)cards.size(); j++) {
            int value = cards[j];
            if (lastSeen[value] != -1) {
                int run = j - lastSeen[value] + 1;
                if (best == -1 || run < best) best = run;
            }
            lastSeen[value] = j;
        }
        return best;
    }
};
