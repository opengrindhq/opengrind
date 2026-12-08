#include <vector>
using namespace std;

class Solution {
public:
    bool canIWin(int maxChoosableInteger, int desiredTotal) {
        if (desiredTotal <= 0) return true;
        int n = maxChoosableInteger;
        if (n * (n + 1) / 2 < desiredTotal) return false;
        vector<signed char> seen(1 << (n + 1), -1);
        return wins(0, 0, n, desiredTotal, seen);
    }

private:
    bool wins(int used, int total, int n, int target, vector<signed char>& seen) {
        if (seen[used] != -1) return seen[used] == 1;
        bool result = false;
        for (int pick = 1; pick <= n && !result; pick++) {
            int bit = 1 << pick;
            if (used & bit) continue;
            if (total + pick >= target || !wins(used | bit, total + pick, n, target, seen)) result = true;
        }
        seen[used] = result ? 1 : 0;
        return result;
    }
};
