#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> isAncestor(vector<int>& parent, vector<int>& xs, vector<int>& ys) {
        int n = parent.size();
        vector<vector<int>> children(n);
        int root = -1;
        for (int v = 0; v < n; v++) {
            if (parent[v] == -1) root = v;
            else children[parent[v]].push_back(v);
        }
        vector<int> tin(n, 0), tout(n, 0);
        int timer = 0;
        vector<pair<int, bool>> stack;
        stack.push_back({root, false});
        while (!stack.empty()) {
            pair<int, bool> top = stack.back();
            stack.pop_back();
            int v = top.first;
            if (top.second) {
                tout[v] = timer;
                continue;
            }
            tin[v] = timer++;
            stack.push_back({v, true});
            for (int c : children[v]) stack.push_back({c, false});
        }
        vector<bool> answer(xs.size());
        for (size_t i = 0; i < xs.size(); i++) {
            int x = xs[i], y = ys[i];
            int first = tin[x], end = tout[x];
            int at = tin[y];
            bool inside = first <= at && at < end;
            answer[i] = inside;
        }
        return answer;
    }
};
