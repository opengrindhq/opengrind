#include <algorithm>
#include <unordered_map>
using namespace std;

class Solution {
public:
    int minDays(int n) {
        unordered_map<int, int> memo;
        memo[0] = 0;
        memo[1] = 1;
        return days(n, memo);
    }

    // Eat the leftover oranges one at a time, then take the half or the two thirds, and count that day.
    int days(int pile, unordered_map<int, int>& memo) {
        auto found = memo.find(pile);
        if (found != memo.end()) return found->second;
        int best = 1 + min(pile % 2 + days(pile / 2, memo), pile % 3 + days(pile / 3, memo));
        memo[pile] = best;
        return best;
    }
};
