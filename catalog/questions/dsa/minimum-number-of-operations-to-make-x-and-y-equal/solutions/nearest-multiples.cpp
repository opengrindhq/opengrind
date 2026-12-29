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
        int walk = value - y;
        int best = walk;
        for (int d : {11, 5}) {
            int low = value / d;
            for (int target : {low, low + 1}) {
                if (target == 0) continue;
                int multiple = target * d;
                int steps = abs(value - multiple);
                int reach = steps + 1;  // walk to the multiple, then divide
                int after = fewest(target, y, memo);
                int total = reach + after;
                best = min(best, total);
            }
        }
        memo[value] = best;
        return best;
    }
};
