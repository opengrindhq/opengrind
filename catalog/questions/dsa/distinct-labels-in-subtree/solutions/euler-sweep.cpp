#include <algorithm>
#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> distinctInSubtrees(vector<int>& parent, vector<int>& labels, vector<int>& queries) {
        int n = parent.size();
        vector<vector<int>> children(n);
        for (int v = 1; v < n; v++) children[parent[v]].push_back(v);
        vector<int> tin(n), tout(n), order;
        vector<pair<int, bool>> todo;
        todo.push_back({0, false});
        while (!todo.empty()) {
            pair<int, bool> top = todo.back();
            todo.pop_back();
            int v = top.first;
            if (top.second) {
                tout[v] = (int)order.size() - 1;
                continue;
            }
            tin[v] = (int)order.size();
            order.push_back(v);
            todo.push_back({v, true});
            for (int c : children[v]) todo.push_back({c, false});
        }
        int m = order.size();
        int q = queries.size();
        vector<int> byEnd(q);
        for (int i = 0; i < q; i++) byEnd[i] = i;
        sort(byEnd.begin(), byEnd.end(), [&](int a, int b) { return tout[queries[a]] < tout[queries[b]]; });
        vector<int> tree(m + 1, 0);
        auto add = [&](int i, int d) {
            for (i++; i <= m; i += i & -i) tree[i] += d;
        };
        auto prefix = [&](int i) {
            int s = 0;
            for (i++; i > 0; i -= i & -i) s += tree[i];
            return s;
        };
        map<int, int> last;
        vector<int> answers(q, 0);
        int qi = 0;
        for (int pos = 0; pos < m; pos++) {
            int c = labels[order[pos]];
            if (last.count(c)) add(last[c], -1);
            add(pos, 1);
            last[c] = pos;
            while (qi < q && tout[queries[byEnd[qi]]] == pos) {
                int idx = byEnd[qi];
                answers[idx] = prefix(pos) - prefix(tin[queries[idx]] - 1);
                qi++;
            }
        }
        return answers;
    }
};
