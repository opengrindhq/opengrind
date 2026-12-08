#include <vector>
using namespace std;

struct Seg {
    bool empty;
    bool ok;
    int first;
    int last;
    int fdir;
    int ldir;
};

Seg emptySeg() { return Seg{true, false, 0, 0, 0, 0}; }

Seg makeLeaf(int x) { return Seg{false, true, x, x, 0, 0}; }

Seg mergeSeg(const Seg& a, const Seg& b) {
    if (a.empty) return b;
    if (b.empty) return a;
    if (!a.ok || !b.ok) return Seg{false, false, a.first, b.last, 0, 0};
    int d = (b.first > a.last) - (b.first < a.last);
    bool ok = d != 0 && d != a.ldir && d != b.fdir;
    return Seg{false, ok, a.first, b.last, a.fdir != 0 ? a.fdir : d, b.ldir != 0 ? b.ldir : d};
}

Seg flipSeg(const Seg& a) {
    if (a.empty) return a;
    return Seg{false, a.ok, a.last, a.first, -a.ldir, -a.fdir};
}

void buildTree(vector<Seg>& t, const vector<int>& vals, int node, int lo, int hi) {
    if (lo == hi) { t[node] = makeLeaf(vals[lo]); return; }
    int mid = (lo + hi) / 2;
    buildTree(t, vals, 2 * node, lo, mid);
    buildTree(t, vals, 2 * node + 1, mid + 1, hi);
    t[node] = mergeSeg(t[2 * node], t[2 * node + 1]);
}

void setValue(vector<Seg>& t, int node, int lo, int hi, int i, int x) {
    if (lo == hi) { t[node] = makeLeaf(x); return; }
    int mid = (lo + hi) / 2;
    if (i <= mid) setValue(t, 2 * node, lo, mid, i, x);
    else setValue(t, 2 * node + 1, mid + 1, hi, i, x);
    t[node] = mergeSeg(t[2 * node], t[2 * node + 1]);
}

Seg querySeg(const vector<Seg>& t, int node, int lo, int hi, int l, int r) {
    if (r < lo || hi < l) return emptySeg();
    if (l <= lo && hi <= r) return t[node];
    int mid = (lo + hi) / 2;
    return mergeSeg(querySeg(t, 2 * node, lo, mid, l, r), querySeg(t, 2 * node + 1, mid + 1, hi, l, r));
}

class Solution {
public:
    vector<bool> alternatingPathQueries(vector<int>& heights, vector<int>& edges, vector<int>& queries) {
        int n = heights.size();
        vector<vector<int>> adj(n);
        for (size_t i = 0; i < edges.size(); i += 2) {
            adj[edges[i]].push_back(edges[i + 1]);
            adj[edges[i + 1]].push_back(edges[i]);
        }
        vector<int> parent(n, -1), depth(n, 0), order, sz(n, 1), heavy(n, -1), head(n), pos(n);
        vector<bool> seen(n, false);
        seen[0] = true;
        vector<int> todo{0};
        while (!todo.empty()) {
            int v = todo.back();
            todo.pop_back();
            order.push_back(v);
            for (int w : adj[v]) {
                if (!seen[w]) { seen[w] = true; parent[w] = v; depth[w] = depth[v] + 1; todo.push_back(w); }
            }
        }
        for (int k = n - 1; k >= 0; k--) {
            int v = order[k], p = parent[v];
            if (p >= 0) {
                sz[p] += sz[v];
                if (heavy[p] == -1 || sz[v] > sz[heavy[p]]) heavy[p] = v;
            }
        }
        int cur = 0;
        vector<int> work{0};
        while (!work.empty()) {
            int top = work.back();
            work.pop_back();
            for (int u = top; u != -1; u = heavy[u]) {
                head[u] = top;
                pos[u] = cur++;
                for (int w : adj[u]) if (w != parent[u] && w != heavy[u]) work.push_back(w);
            }
        }
        vector<int> values(n);
        for (int v = 0; v < n; v++) values[pos[v]] = heights[v];
        vector<Seg> tree(4 * n);
        buildTree(tree, values, 1, 0, n - 1);
        vector<bool> answers;
        for (size_t i = 0; i < queries.size(); i += 3) {
            int kind = queries[i], x = queries[i + 1], y = queries[i + 2];
            if (kind == 1) { setValue(tree, 1, 0, n - 1, pos[x], y); continue; }
            Seg left = emptySeg(), right = emptySeg();
            int a = x, b = y;
            while (head[a] != head[b]) {
                if (depth[head[a]] >= depth[head[b]]) {
                    left = mergeSeg(left, flipSeg(querySeg(tree, 1, 0, n - 1, pos[head[a]], pos[a])));
                    a = parent[head[a]];
                } else {
                    right = mergeSeg(querySeg(tree, 1, 0, n - 1, pos[head[b]], pos[b]), right);
                    b = parent[head[b]];
                }
            }
            Seg middle = pos[a] >= pos[b] ? flipSeg(querySeg(tree, 1, 0, n - 1, pos[b], pos[a])) : querySeg(tree, 1, 0, n - 1, pos[a], pos[b]);
            Seg total = mergeSeg(mergeSeg(left, middle), right);
            answers.push_back(total.empty || total.ok);
        }
        return answers;
    }
};
