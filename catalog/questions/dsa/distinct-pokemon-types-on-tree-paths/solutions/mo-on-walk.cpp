#include <algorithm>
#include <cmath>
#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countDistinctTypes(int n, vector<vector<int>>& roads, vector<int>& types, vector<vector<int>>& queries) {
        vector<vector<int>> adj(n);
        for (auto& r : roads) {
            adj[r[0]].push_back(r[1]);
            adj[r[1]].push_back(r[0]);
        }
        vector<int> parent(n, 0), depth(n, 0), tin(n, 0), tout(n, 0), it(n, 0);
        vector<bool> seen(n, false);
        vector<int> walk = {0}, st = {0};
        seen[0] = true;
        while (!st.empty()) {
            int v = st.back();
            if (it[v] < (int)adj[v].size()) {
                int w = adj[v][it[v]++];
                if (!seen[w]) {
                    seen[w] = true;
                    parent[w] = v;
                    depth[w] = depth[v] + 1;
                    tin[w] = walk.size();
                    walk.push_back(w);
                    st.push_back(w);
                }
            } else {
                st.pop_back();
                tout[v] = walk.size();
                walk.push_back(v);
            }
        }
        int logs = 1;
        while ((1 << logs) <= n) logs++;
        vector<vector<int>> up(logs, vector<int>(n, 0));
        up[0] = parent;
        for (int k = 1; k < logs; k++)
            for (int v = 0; v < n; v++) up[k][v] = up[k - 1][up[k - 1][v]];
        auto lca = [&](int a, int b) {
            if (depth[a] < depth[b]) swap(a, b);
            int diff = depth[a] - depth[b];
            for (int k = 0; diff > 0; k++, diff >>= 1)
                if (diff & 1) a = up[k][a];
            if (a == b) return a;
            for (int k = logs - 1; k >= 0; k--)
                if (up[k][a] != up[k][b]) { a = up[k][a]; b = up[k][b]; }
            return up[0][a];
        };
        map<int, int> ids;
        vector<int> col(n);
        for (int i = 0; i < n; i++) {
            if (!ids.count(types[i])) {
                int id = ids.size();
                ids[types[i]] = id;
            }
            col[i] = ids[types[i]];
        }
        int m = queries.size();
        struct Q { int l, r, extra, idx; };
        vector<Q> qs(m);
        for (int j = 0; j < m; j++) {
            int u = queries[j][0], v = queries[j][1];
            if (tin[u] > tin[v]) swap(u, v);
            int meet = lca(u, v);
            int left = meet == u ? tin[u] : tout[u];
            int right = tin[v];
            int extra = meet == u ? -1 : meet;
            qs[j] = {left, right, extra, j};
        }
        int root = 1;
        while ((root + 1) * (root + 1) <= m) root++;
        int block = max(1, (int)walk.size() / root);
        sort(qs.begin(), qs.end(), [&](const Q& a, const Q& b) {
            int ba = a.l / block, bb = b.l / block;
            if (ba != bb) return ba < bb;
            return ba % 2 == 0 ? a.r < b.r : a.r > b.r;
        });
        vector<bool> inc(n, false);
        vector<int> cnt(ids.size(), 0);
        int distinct = 0;
        auto flip = [&](int pos) {
            int x = walk[pos], c = col[x];
            if (inc[x]) {
                inc[x] = false;
                if (--cnt[c] == 0) distinct--;
            } else {
                inc[x] = true;
                if (++cnt[c] == 1) distinct++;
            }
        };
        vector<int> answer(m, 0);
        int cl = 0, cr = -1;
        for (const Q& q : qs) {
            while (cr < q.r) flip(++cr);
            while (cl > q.l) flip(--cl);
            while (cr > q.r) flip(cr--);
            while (cl < q.l) flip(cl++);
            int ans = distinct;
            if (q.extra >= 0 && cnt[col[q.extra]] == 0) ans++;
            answer[q.idx] = ans;
        }
        return answer;
    }
};
