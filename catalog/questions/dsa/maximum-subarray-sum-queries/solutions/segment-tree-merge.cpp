#include <algorithm>
#include <optional>
#include <vector>
using namespace std;

struct Node {
    long long t, p, s, b;
};

static optional<Node> combineNodes(const optional<Node>& a, const optional<Node>& b) {
    if (!a) return b;
    if (!b) return a;
    return Node{a->t + b->t, max(a->p, a->t + b->p), max(b->s, b->t + a->s), max({a->b, b->b, a->s + b->p})};
}

class Solution {
public:
    vector<long long> maxSubarrayQueries(vector<int>& arr, vector<vector<int>>& queries) {
        int n = arr.size();
        tree.assign(4 * n, Node{0, 0, 0, 0});
        build(arr, 1, 0, n - 1);
        vector<long long> out;
        for (auto& q : queries) out.push_back(query(1, 0, n - 1, q[0], q[1])->b);
        return out;
    }

private:
    vector<Node> tree;

    void build(const vector<int>& arr, int node, int lo, int hi) {
        if (lo == hi) {
            tree[node] = Node{arr[lo], arr[lo], arr[lo], arr[lo]};
            return;
        }
        int mid = (lo + hi) / 2;
        build(arr, 2 * node, lo, mid);
        build(arr, 2 * node + 1, mid + 1, hi);
        tree[node] = *combineNodes(tree[2 * node], tree[2 * node + 1]);
    }

    optional<Node> query(int node, int lo, int hi, int l, int r) {
        if (r < lo || hi < l) return nullopt;
        if (l <= lo && hi <= r) return tree[node];
        int mid = (lo + hi) / 2;
        return combineNodes(query(2 * node, lo, mid, l, r), query(2 * node + 1, mid + 1, hi, l, r));
    }
};
