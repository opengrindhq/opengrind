#include <algorithm>
#include <cstdlib>
#include <unordered_map>
using namespace std;

class Solution {
public:
    int minimumOperationsToMakeEqual(int x, int y) {
        unordered_map<int, int> memo;
        return fewest(x, y, memo);
    }

private:
    int fewest(int value, int y, unordered_map<int, int>& memo) {
        // Dividing never raises the value, so at or below y only adding 1 helps.
        if (value <= y) return y - value;
        auto it = memo.find(value);
        if (it != memo.end()) return it->second;
        int best = value - y;
        for (int d : {11, 5}) {
            int low = value / d;
            for (int target : {low, low + 1}) {
                if (target == 0) continue;
                int steps = abs(value - target * d) + 1;
                best = min(best, steps + fewest(target, y, memo));
            }
        }
        memo[value] = best;
        return best;
    }
};
