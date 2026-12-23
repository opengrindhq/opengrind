#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int lastStoneWeight(vector<int>& stones) {
        int n = (int)stones.size();
        int total = 0;
        for (int weight : stones) total += weight;
        int best = total;
        for (int mask = 0; mask < (1 << n); mask++) {
            // Bit i of the mask says whether stone i goes in this pile.
            int pile = 0;
            for (int i = 0; i < n; i++)
                if (mask >> i & 1) pile += stones[i];
            int other = total - pile;
            int gap = abs(other - pile);
            best = min(best, gap);
        }
        return best;
    }
};
