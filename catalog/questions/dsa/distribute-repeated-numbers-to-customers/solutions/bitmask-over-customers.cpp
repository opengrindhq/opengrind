#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    bool canDistribute(vector<int>& nums, vector<int>& quantity) {
        map<int, int> count;
        for (int x : nums) {
            count[x]++;
        }
        int m = quantity.size();
        int full = 1 << m;
        vector<int> need(full, 0);
        for (int mask = 1; mask < full; mask++) {
            int low = mask & -mask;
            need[mask] = need[mask ^ low] + quantity[__builtin_ctz(mask)];
        }
        vector<bool> served(full, false);
        served[0] = true;
        for (auto& entry : count) {
            int have = entry.second;
            vector<bool> grown = served;
            for (int mask = 1; mask < full; mask++) {
                if (grown[mask]) {
                    continue;
                }
                for (int sub = mask; sub > 0; sub = (sub - 1) & mask) {
                    int rest = mask ^ sub;
                    if (need[sub] <= have && served[rest]) {
                        grown[mask] = true;
                        break;
                    }
                }
            }
            served = grown;
        }
        return served[full - 1];
    }
};
