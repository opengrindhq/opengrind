#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    // Stands in for "no such choice"; far below any real sum, and clamped so it never overflows.
    static const long long NEG = -1000000000000000LL;

    // Fields a, b, c, d hold the best sums for (first picked?, last picked?) = (0,0), (0,1), (1,0), (1,1).
    struct Node {
        long long a, b, c, d;
    };

    static Node merge(const Node& L, const Node& R) {
        Node res;
        // The two ends meeting at the seam may not both be picked.
        res.a = max({NEG, L.a + R.a, L.a + R.c, L.b + R.a});
        res.b = max({NEG, L.a + R.b, L.a + R.d, L.b + R.b});
        res.c = max({NEG, L.c + R.a, L.c + R.c, L.d + R.a});
        res.d = max({NEG, L.c + R.b, L.c + R.d, L.d + R.b});
        return res;
    }

public:
    int bestPicksSumAfterUpdates(vector<int>& nums, vector<vector<int>>& queries) {
        const long long MOD = 1000000007LL;
        int n = (int)nums.size();
        int size = 1;
        while (size < n) size *= 2;
        // Padding leaves hold 0, which never changes the best sum.
        vector<Node> tree(2 * size, Node{0, NEG, NEG, 0});
        for (int i = 0; i < n; i++) tree[size + i] = Node{0, NEG, NEG, nums[i]};
        for (int node = size - 1; node >= 1; node--) tree[node] = merge(tree[2 * node], tree[2 * node + 1]);

        long long total = 0;
        for (auto& q : queries) {
            int node = size + q[0];
            tree[node] = Node{0, NEG, NEG, q[1]};
            for (node /= 2; node >= 1; node /= 2) tree[node] = merge(tree[2 * node], tree[2 * node + 1]);
            long long best = max({tree[1].a, tree[1].b, tree[1].c, tree[1].d});
            total = (total + best) % MOD;
        }
        return (int)total;
    }
};
