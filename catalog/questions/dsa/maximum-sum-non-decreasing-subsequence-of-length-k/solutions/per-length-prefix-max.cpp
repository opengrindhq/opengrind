#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSumOfLengthK(vector<int>& nums, int k) {
        int n = nums.size();
        if (k > n) return -1;
        vector<int> vals(nums);
        sort(vals.begin(), vals.end());
        vals.erase(unique(vals.begin(), vals.end()), vals.end());
        int m = vals.size();
        const long long NEG = -(1LL << 60);
        vector<vector<long long>> trees(k + 1, vector<long long>(m + 1, NEG));
        for (int x : nums) {
            int r = lower_bound(vals.begin(), vals.end(), x) - vals.begin() + 1;
            for (int l = k; l >= 1; l--) {
                long long val;
                if (l == 1) {
                    val = x;
                } else {
                    long long prev = query(trees[l - 1], r, NEG);
                    if (prev == NEG) continue;
                    val = prev + x;
                }
                update(trees[l], r, val);
            }
        }
        long long ans = query(trees[k], m, NEG);
        return ans == NEG ? -1 : (int)ans;
    }

private:
    static long long query(const vector<long long>& tree, int i, long long neg) {
        long long best = neg;
        for (; i > 0; i -= i & -i) best = max(best, tree[i]);
        return best;
    }

    static void update(vector<long long>& tree, int i, long long val) {
        for (; i < (int)tree.size(); i += i & -i) tree[i] = max(tree[i], val);
    }
};
