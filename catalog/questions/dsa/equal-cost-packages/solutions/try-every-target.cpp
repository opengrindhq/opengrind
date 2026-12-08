#include <algorithm>
#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    int maxEqualPackages(vector<int>& itemCosts) {
        map<int, int> counts;
        int top = 0;
        for (int cost : itemCosts) {
            counts[cost]++;
            top = max(top, cost);
        }
        int best = 0;
        for (int target = 0; target <= 2 * top; target++) {
            int packages = counts.count(target) ? counts[target] : 0;
            for (auto &[x, cx] : counts) {
                int y = target - x;
                if (x > y || x == target || y == target) continue;
                if (x == y) packages += cx / 2;
                else if (counts.count(y)) packages += min(cx, counts[y]);
            }
            best = max(best, packages);
        }
        return best;
    }
};
