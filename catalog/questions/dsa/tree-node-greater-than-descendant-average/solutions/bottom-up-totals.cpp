#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string isStable(vector<int>& values, vector<int>& parent) {
        int n = values.size();
        vector<vector<int>> children(n);
        int root = -1;
        for (int i = 0; i < n; i++) {
            if (parent[i] == -1) root = i;
            else children[parent[i]].push_back(i);
        }

        // An order that lists every parent before its children.
        vector<int> order;
        vector<int> stack = {root};
        while (!stack.empty()) {
            int v = stack.back();
            stack.pop_back();
            order.push_back(v);
            for (int c : children[v]) stack.push_back(c);
        }

        // A subtree is a node and everything below it. Each one starts as the node alone.
        vector<long long> subtreeSum(values.begin(), values.end());
        vector<long long> subtreeCount(n, 1);
        for (int k = n - 1; k >= 0; k--) {
            int u = order[k];
            // The children have already handed up their subtrees. Leave the node itself out.
            long long sumBelow = subtreeSum[u] - values[u];
            long long countBelow = subtreeCount[u] - 1;
            long long scaled = values[u] * countBelow; // compared with the sum, so nothing is divided
            if (countBelow > 0 && scaled <= sumBelow) return "UNSTABLE";
            if (u != root) {
                subtreeSum[parent[u]] += subtreeSum[u];
                subtreeCount[parent[u]] += subtreeCount[u];
            }
        }
        return "STABLE";
    }
};
