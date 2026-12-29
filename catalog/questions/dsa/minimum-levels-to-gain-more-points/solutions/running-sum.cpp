#include <vector>
using namespace std;

class Solution {
public:
    int minimumLevels(vector<int>& possible) {
        int n = (int)possible.size();
        int total = 0;
        for (int x : possible) {
            total += x ? 1 : -1;
        }
        int alice = 0;
        // Alice plays at most n - 1 levels, so Bob always has one left.
        for (int played = 1; played < n; played++) {
            int point = possible[played - 1] ? 1 : -1;
            alice += point;
            // The two scores always add up to total.
            int bob = total - alice;
            if (alice > bob) return played;
        }
        return -1;
    }
};
