#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxEqualPackages(vector<int>& itemCosts) {
        int n = itemCosts.size();
        int top = *max_element(itemCosts.begin(), itemCosts.end());
        int best = 0;
        for (int target = 0; target <= 2 * top; target++) {
            vector<int> packageOf(n, 0);  // 0 means the item is in no package yet
            int packages = 0;
            for (int i = 0; i < n; i++) {
                if (packageOf[i] > 0 || itemCosts[i] > target) continue;
                if (itemCosts[i] == target) {
                    packages++;
                    packageOf[i] = packages;
                    continue;
                }
                for (int j = i + 1; j < n; j++) {
                    // an item that costs the whole total is a package alone
                    if (packageOf[j] == 0 && itemCosts[j] != target && itemCosts[i] + itemCosts[j] == target) {
                        packages++;
                        packageOf[i] = packages;
                        packageOf[j] = packages;
                        break;
                    }
                }
            }
            best = max(best, packages);
        }
        return best;
    }
};
