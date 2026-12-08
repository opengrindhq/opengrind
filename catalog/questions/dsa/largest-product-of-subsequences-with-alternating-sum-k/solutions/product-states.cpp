#include <bitset>
#include <map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int maxProduct(vector<int>& nums, int k, int limit) {
        const int OFF = 1800;
        const int OVER = limit + 1;
        // (parity, product) -> bitset of alternating sums; bit OFF + sum is set for each reachable sum.
        map<pair<int, int>, bitset<3601>> cur;
        for (int v : nums) {
            int start = v == 0 ? 0 : (v <= limit ? v : OVER);
            map<pair<int, int>, bitset<3601>> ext;
            ext[make_pair(1, start)].set(OFF + v);
            for (const auto& kv : cur) {
                int par = kv.first.first, p = kv.first.second;
                bitset<3601> moved = par == 0 ? (kv.second << v) : (kv.second >> v);
                ext[make_pair(1 - par, times(p, v, limit, OVER))] |= moved;
            }
            for (const auto& kv : ext) cur[kv.first] |= kv.second;
        }
        int target = OFF + k;
        int best = -1;
        if (target >= 0 && target <= 2 * OFF) {
            for (const auto& kv : cur) {
                int p = kv.first.second;
                if (p != OVER && kv.second[target]) best = max(best, p);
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
