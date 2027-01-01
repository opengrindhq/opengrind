#include <vector>
#include <utility>
using namespace std;

class Solution {
public:
    vector<int> maxGeneticDifference(vector<int>& parents, vector<vector<int>>& queries) {
        const int BITS = 18;
        int n = parents.size();
        vector<vector<int>> children(n);
        int root = 0;
        for (int node = 0; node < n; node++) {
            if (parents[node] == -1) root = node;
            else children[parents[node]].push_back(node);
        }
        vector<vector<pair<int, int>>> asks(n);
        for (int qi = 0; qi < (int)queries.size(); qi++) asks[queries[qi][0]].push_back({queries[qi][1], qi});

        int size = n * BITS + 2;
        vector<int> left(size, 0), right(size, 0), count(size, 0);
        int freeNode = 1;
        vector<int> answers(queries.size(), 0);
        vector<int> stack = {root};
        while (!stack.empty()) {
            int node = stack.back();
            stack.pop_back();
            if (node >= 0) {
                int cur = 0;
                for (int b = BITS - 1; b >= 0; b--) {
                    bool one = (node >> b) & 1;
                    int nxt = one ? right[cur] : left[cur];
                    if (nxt == 0) {
                        nxt = freeNode++;
                        if (one) right[cur] = nxt;
                        else left[cur] = nxt;
                    }
                    count[nxt]++;
                    cur = nxt;
                }
                for (auto &ask : asks[node]) {
                    int val = ask.first, qi = ask.second;
                    cur = 0;
                    int res = 0;
                    for (int b = BITS - 1; b >= 0; b--) {
                        int wantOne = 1 - ((val >> b) & 1);
                        int child = wantOne ? right[cur] : left[cur];
                        if (child != 0 && count[child] > 0) {
                            res |= 1 << b;
                            cur = child;
                        } else {
                            cur = wantOne ? left[cur] : right[cur];
                        }
                    }
                    answers[qi] = res;
                }
                stack.push_back(~node);
                for (int c : children[node]) stack.push_back(c);
            } else {
                int leaving = ~node;
                int cur = 0;
                for (int b = BITS - 1; b >= 0; b--) {
                    cur = ((leaving >> b) & 1) ? right[cur] : left[cur];
                    count[cur]--;
                }
            }
        }
        return answers;
    }
};
