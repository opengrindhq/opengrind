#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int maxEqualPackages(vector<int>& itemCosts) {
        unordered_map<int, int> counts;
        int top = 0;
        for (int cost : itemCosts) {
            counts[cost]++;
            top = max(top, cost);
        }
        int best = 0;
        for (int target = 0; target <= 2 * top; target++) {
            int packages = 0;
            for (auto& [cost, copies] : counts) {
                int partner = target - cost;
                int made;
                if (cost == target) made = copies;  // each one is a package alone
                else if (cost == 0 || partner < cost || !counts.count(partner)) continue;  // no pair here, or counted from its smaller cost
                else if (partner == cost) made = copies / 2;
                else made = min(copies, counts.at(partner));
                packages += made;
            }
            best = max(best, packages);
        }
        return best;
    }
};
