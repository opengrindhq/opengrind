#include <queue>
#include <stack>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> printCommonElements(vector<int>& tree1, vector<int>& tree2) {
        vector<int> xs = inOrder(tree1), ys = inOrder(tree2);
        vector<int> common;
        size_t i = 0, j = 0;
        while (i < xs.size() && j < ys.size()) {
            if (xs[i] == ys[j]) {
                common.push_back(xs[i]);
                i++;
                j++;
            } else if (xs[i] < ys[j]) {
                i++;
            } else {
                j++;
            }
        }
        return common;
    }

    vector<int> inOrder(const vector<int>& levels) {
        int n = (int)levels.size();
        if (n == 0 || levels[0] == -1) return {};
        vector<int> val(n), lft(n, -1), rgt(n, -1);
        val[0] = levels[0];
        int count = 1;
        queue<int> q;
        q.push(0);
        int pos = 1;
        while (!q.empty() && pos < n) {
            int node = q.front();
            q.pop();
            for (int side = 0; side < 2 && pos < n; side++, pos++) {
                if (levels[pos] == -1) continue;
                val[count] = levels[pos];
                if (side == 0) lft[node] = count; else rgt[node] = count;
                q.push(count++);
            }
        }
        vector<int> out;
        stack<int> st;
        int node = 0;
        while (!st.empty() || node != -1) {
            while (node != -1) {
                st.push(node);
                node = lft[node];
            }
            node = st.top();
            st.pop();
            out.push_back(val[node]);
            node = rgt[node];
        }
        return out;
    }
};
