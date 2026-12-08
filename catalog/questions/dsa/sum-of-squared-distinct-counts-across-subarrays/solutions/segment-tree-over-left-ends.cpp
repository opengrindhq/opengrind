#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int sumCounts(vector<int>& nums) {
        const long long MOD = 1000000007LL;
        int n = nums.size();
        int size = 1;
        while (size < n) size *= 2;
        vector<long long> length(2 * size, 1), add(2 * size, 0), s1(2 * size, 0), s2(2 * size, 0);
        for (int v = size - 1; v >= 1; v--) length[v] = 2 * length[2 * v];
        unordered_map<int, int> last;
        long long total = 0;
        auto pull = [&](int node) {
            long long a = add[node], c = s1[2 * node] + s1[2 * node + 1];
            s1[node] = a * length[node] + c;
            s2[node] = a * a * length[node] + 2 * a * c + s2[2 * node] + s2[2 * node + 1];
        };
        for (int r = 0; r < n; r++) {
            auto found = last.find(nums[r]);
            int start = (found == last.end() ? -1 : found->second) + 1;
            last[nums[r]] = r;
            int lo = start + size, hi = r + size + 1;
            int leftLeaf = lo, rightLeaf = hi - 1;
            while (lo < hi) {
                if (lo & 1) {
                    s2[lo] += 2 * s1[lo] + length[lo];
                    s1[lo] += length[lo];
                    add[lo]++;
                    lo++;
                }
                if (hi & 1) {
                    hi--;
                    s2[hi] += 2 * s1[hi] + length[hi];
                    s1[hi] += length[hi];
                    add[hi]++;
                }
                lo >>= 1;
                hi >>= 1;
            }
            int v = leftLeaf >> 1, w = rightLeaf >> 1;
            while (v) {
                pull(v);
                if (w != v) pull(w);
                v >>= 1;
                w >>= 1;
            }
            total = (total + s2[1]) % MOD;
        }
        return (int)total;
    }
};
