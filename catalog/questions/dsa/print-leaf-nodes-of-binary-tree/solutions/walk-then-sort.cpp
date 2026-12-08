#include <algorithm>
#include <array>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> printLeafNodes(vector<int>& tree) {
        int n = tree.size();
        // Each queued entry is {column, depth, value}. Parents take the next two entries as children.
        queue<array<int, 3>> q;
        q.push({0, 0, tree[0]});
        vector<array<int, 3>> leaves;
        int pos = 1;
        while (!q.empty()) {
            array<int, 3> node = q.front();
            q.pop();
            int col = node[0], depth = node[1], value = node[2];
            int left = pos < n ? tree[pos] : -1;
            int right = pos + 1 < n ? tree[pos + 1] : -1;
            pos += 2;
            if (left == -1 && right == -1) leaves.push_back({col, depth, value});
            if (left != -1) q.push({col - 1, depth + 1, left});
            if (right != -1) q.push({col + 1, depth + 1, right});
        }
        sort(leaves.begin(), leaves.end());
        vector<int> result;
        for (auto& leaf : leaves) result.push_back(leaf[2]);
        return result;
    }
};
