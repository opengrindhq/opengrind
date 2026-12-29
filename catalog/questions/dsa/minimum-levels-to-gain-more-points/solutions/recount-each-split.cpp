#include <vector>
using namespace std;

class Solution {
public:
    int minimumLevels(vector<int>& possible) {
        int n = (int)possible.size();
        for (int played = 1; played < n; played++) {
            // Alice plays levels 0 to played - 1.
            int alice = 0;
            for (int i = 0; i < played; i++) {
                alice += possible[i] ? 1 : -1;
            }
            // Bob plays the rest.
            int bob = 0;
            for (int j = played; j < n; j++) {
                bob += possible[j] ? 1 : -1;
            }
            if (alice > bob) return played;
        }
        return -1;
    }
};
