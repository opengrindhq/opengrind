#include <set>
using namespace std;

class Solution {
public:
    bool canIWin(int maxChoosableInteger, int desiredTotal) {
        int n = maxChoosableInteger;
        if (desiredTotal <= 0) return true;
        // Even the whole pool falls short, so nobody ever reaches the target.
        if (n * (n + 1) / 2 < desiredTotal) return false;
        return wins({}, 0, n, desiredTotal);
    }

private:
    // Can the player to move force a win from here?
    bool wins(const set<int>& taken, int total, int n, int target) {
        bool result = false;
        for (int pick = 1; pick <= n && !result; pick++) {
            if (taken.count(pick)) continue;
            int after = total + pick;
            set<int> next = taken;
            next.insert(pick);
            bool replyWins = after < target && wins(next, after, n, target);
            if (!replyWins) result = true;
        }
        return result;
    }
};
