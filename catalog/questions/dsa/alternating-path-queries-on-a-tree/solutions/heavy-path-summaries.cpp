#include <algorithm>
#include <vector>
using namespace std;

// What a stretch keeps. A step is 1 for up, -1 for down and 0 for none.
struct Summary {
    bool empty = true;
    bool ok = false;
    int firstHeight = 0, lastHeight = 0;
    int firstStep = 0, lastStep = 0;
};

class Solution {
    int leaves = 1;
    vector<int> parent, depth, head, pos;
    vector<Summary> tree;

    static Summary single(int height) { return {false, true, height, height, 0, 0}; }

    static Summary merge(const Summary& p, const Summary& q) {
        if (p.empty) return q;
        if (q.empty) return p;
        // The only new step is from p's last height to q's first.
        int step = (q.firstHeight > p.lastHeight) - (q.firstHeight < p.lastHeight);
        bool ok = p.ok && q.ok && step != 0 && step != p.lastStep && step != q.firstStep;
        return {false, ok, p.firstHeight, q.lastHeight, p.firstStep ? p.firstStep : step, q.lastStep ? q.lastStep : step};
    }

    // The same stretch read from its other end.
    static Summary flip(const Summary& p) {
        return {p.empty, p.ok, p.lastHeight, p.firstHeight, -p.lastStep, -p.firstStep};
    }

    // Join the few nodes that exactly cover positions low to high, in order.
    Summary read(int low, int high) const {
        Summary front, back;
        for (int i = low + leaves, j = high + leaves + 1; i < j; i /= 2, j /= 2) {
            if (i % 2 == 1) front = merge(front, tree[i++]);
            if (j % 2 == 1) back = merge(tree[--j], back);
        }
        return merge(front, back);
    }

    bool pathOk(int a, int b) const {
        Summary left, right;
        while (head[a] != head[b]) {
            // Take the chain whose head is deeper, up to its head, then step to the head's parent.
            if (depth[head[a]] >= depth[head[b]]) {
                int low = pos[head[a]], high = pos[a];
                left = merge(left, flip(read(low, high)));
                a = parent[head[a]];
            } else {
                int low = pos[head[b]], high = pos[b];
                right = merge(read(low, high), right);
                b = parent[head[b]];
            }
        }
        int low = min(pos[a], pos[b]), high = max(pos[a], pos[b]);
        Summary middle = read(low, high);
        if (pos[a] > pos[b]) middle = flip(middle);
        Summary total = merge(merge(left, middle), right);
        return total.ok;
    }

public:
    vector<bool> alternatingPathQueries(vector<int>& heights, vector<int>& edges, vector<int>& queries) {
        int n = heights.size();
        vector<vector<int>> adj(n);
        for (size_t i = 0; i < edges.size(); i += 2) {
            adj[edges[i]].push_back(edges[i + 1]);
            adj[edges[i + 1]].push_back(edges[i]);
        }

        // Root the tree at city 0. order lists every parent before its children.
        parent.assign(n, -1);
        depth.assign(n, 0);
        vector<int> order{0};
        for (size_t k = 0; k < order.size(); k++) {
            int v = order[k];
            for (int w : adj[v]) {
                if (w != parent[v]) {
                    parent[w] = v;
                    depth[w] = depth[v] + 1;
                    order.push_back(w);
                }
            }
        }

        // size: cities in this part of the tree. heavy: the child with the largest part.
        vector<int> size(n, 1), heavy(n, -1);
        for (int k = n - 1; k > 0; k--) {
            int v = order[k], p = parent[v];
            size[p] += size[v];
            if (heavy[p] == -1 || size[v] > size[heavy[p]]) heavy[p] = v;
        }

        // A chain starts at the root and at every child that isn't the heavy one.
        // Lay the chains out one after the other on a line, so part of a chain is a range of positions.
        head.assign(n, -1);
        pos.assign(n, -1);
        vector<int> line;
        for (int top : order) {
            if (top != 0 && heavy[parent[top]] == top) continue;
            for (int u = top; u != -1; u = heavy[u]) {
                head[u] = top;
                pos[u] = line.size();
                line.push_back(u);
            }
        }

        // A segment tree over the line: the children of a node are 2 * node and 2 * node + 1, the leaves start at leaves.
        leaves = 1;
        while (leaves < n) leaves *= 2;
        tree.assign(2 * leaves, Summary());
        for (int i = 0; i < n; i++) tree[leaves + i] = single(heights[line[i]]);
        for (int node = leaves - 1; node > 0; node--) tree[node] = merge(tree[2 * node], tree[2 * node + 1]);

        vector<bool> answers;
        for (size_t q = 0; q < queries.size(); q += 3) {
            int kind = queries[q], x = queries[q + 1], y = queries[q + 2];
            if (kind == 2) {
                answers.push_back(pathOk(x, y));
                continue;
            }
            int node = pos[x] + leaves;
            tree[node] = single(y);
            while (node > 1) {
                node /= 2;
                tree[node] = merge(tree[2 * node], tree[2 * node + 1]);
            }
        }
        return answers;
    }
};
