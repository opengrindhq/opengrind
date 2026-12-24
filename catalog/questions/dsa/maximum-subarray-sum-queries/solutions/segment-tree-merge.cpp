#include <algorithm>
#include <optional>
#include <vector>
using namespace std;

// One stretch of the list, summed up in four numbers.
struct Node {
    long long total, prefix, suffix, best;
};

class Solution {
public:
    vector<long long> maxSubarrayQueries(vector<int>& arr, vector<vector<int>>& queries) {
        int n = arr.size();
        // The children of a node are at 2 * node and 2 * node + 1.
        tree.assign(4 * n, Node{0, 0, 0, 0});
        build(arr, 1, 0, n - 1);
        vector<long long> answers;
        for (auto& q : queries) answers.push_back(query(1, 0, n - 1, q[0], q[1])->best);
        return answers;
    }

private:
    vector<Node> tree;

    // nullopt is a part with nothing of the range in it.
    static optional<Node> join(const optional<Node>& a, const optional<Node>& b) {
        if (!a) return b;
        if (!b) return a;
        long long crossing = a->suffix + b->prefix;
        return Node{a->total + b->total,
                    max(a->prefix, a->total + b->prefix),
                    max(b->suffix, b->total + a->suffix),
                    max({a->best, b->best, crossing})};
    }

    Node build(const vector<int>& arr, int node, int lo, int hi) {
        if (lo == hi) {
            tree[node] = Node{arr[lo], arr[lo], arr[lo], arr[lo]};
            return tree[node];
        }
        int mid = (lo + hi) / 2;
        Node left = build(arr, 2 * node, lo, mid);
        Node right = build(arr, 2 * node + 1, mid + 1, hi);
        Node joined = *join(left, right);
        tree[node] = joined;
        return joined;
    }

    optional<Node> query(int node, int lo, int hi, int l, int r) {
        if (r < lo || hi < l) return nullopt;
        if (l <= lo && hi <= r) return tree[node];
        int mid = (lo + hi) / 2;
        optional<Node> left = query(2 * node, lo, mid, l, r);
        optional<Node> right = query(2 * node + 1, mid + 1, hi, l, r);
        return join(left, right);
    }
};
