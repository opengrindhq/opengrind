#include <bitset>
#include <map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int maxProduct(vector<int>& nums, int k, int limit) {
        int OFF = 0;  // every alternating sum lies between -OFF and OFF, and OFF is at most 1800
        for (int v : nums) OFF += v;
        const int OVER = limit + 1;
        // (parity, product) -> bitset of alternating sums; bit OFF + sum is set for each reachable sum.
        map<pair<int, int>, bitset<3601>> cur;
        for (int v : nums) {
            int start = times(1, v, limit, OVER);
            map<pair<int, int>, bitset<3601>> ext;
            ext[make_pair(1, start)].set(OFF + v);
            for (const auto& kv : cur) {
                int par = kv.first.first, p = kv.first.second;
                bitset<3601> moved = par == 0 ? (kv.second << v) : (kv.second >> v);
                int grown = times(p, v, limit, OVER);
                ext[make_pair(1 - par, grown)] |= moved;
            }
            for (const auto& kv : ext) cur[kv.first] |= kv.second;
        }
        int target = OFF + k;
        int best = -1;
        if (target >= 0 && target <= 2 * OFF) {
            for (const auto& kv : cur) {
                int product = kv.first.second;
                if (product != OVER && kv.second[target]) {
                    int found = product;
                    best = max(best, found);
                }
            }
        }
        return best;
    }

private:
    static int times(int p, int v, int limit, int OVER) {
        if (v == 0 || p == 0) return 0;
        if (p == OVER || (long long)p * v > limit) return OVER;
        return p * v;
    }
};
