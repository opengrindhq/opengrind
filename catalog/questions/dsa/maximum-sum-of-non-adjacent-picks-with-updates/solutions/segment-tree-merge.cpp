#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    // Stands in for "no such choice"; far below any real sum, and clamped so it never overflows.
    static const long long NEG = -1000000000000000LL;

    // The best sums for one stretch, by which of its two ends are picked.
    struct Node {
        long long none, last, first, both;
    };

    static Node merge(const Node& left, const Node& right) {
        Node merged;
        // At the cut, left's last and right's first may not both be picked.
        merged.none = max({NEG, left.none + right.none, left.none + right.first, left.last + right.none});
        merged.last = max({NEG, left.none + right.last, left.none + right.both, left.last + right.last});
        merged.first = max({NEG, left.first + right.none, left.first + right.first, left.both + right.none});
        merged.both = max({NEG, left.first + right.last, left.first + right.both, left.both + right.last});
        return merged;
    }

public:
    int bestPicksSumAfterUpdates(vector<int>& nums, vector<vector<int>>& queries) {
        const long long MOD = 1000000007LL;
        int n = (int)nums.size();
        int size = 1;
        while (size < n) size *= 2;
        // The children of a node are at 2 * node and 2 * node + 1; the leaves start at size.
        // Padding leaves hold 0, which never changes the best sum.
        vector<Node> tree(2 * size, Node{0, NEG, NEG, 0});
        for (int i = 0; i < n; i++) tree[size + i] = Node{0, NEG, NEG, nums[i]};
        for (int node = size - 1; node >= 1; node--) tree[node] = merge(tree[2 * node], tree[2 * node + 1]);

        long long total = 0;
        for (auto& q : queries) {
            int node = size + q[0];
            tree[node] = Node{0, NEG, NEG, q[1]};
            while (node > 1) {
                node /= 2;
                tree[node] = merge(tree[2 * node], tree[2 * node + 1]);
            }
            long long best = max({tree[1].none, tree[1].last, tree[1].first, tree[1].both});
            total = (total + best) % MOD;
        }
        return (int)total;
    }
};
