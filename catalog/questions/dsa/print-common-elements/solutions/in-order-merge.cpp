#include <queue>
#include <stack>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> printCommonElements(vector<int>& tree1, vector<int>& tree2) {
        vector<int> xs = treeInOrder(tree1), ys = treeInOrder(tree2);
        vector<int> common;
        size_t i = 0, j = 0;
        while (i < xs.size() && j < ys.size()) {
            int a = xs[i], b = ys[j];
            if (a == b) {
                common.push_back(a);
                i++;
                j++;
            } else if (a < b) {
                i++;
            } else {
                j++;
            }
        }
        return common;
    }

    vector<int> treeInOrder(const vector<int>& levels) {
        int n = (int)levels.size();
        if (n == 0 || levels[0] == -1) return {};
        vector<int> value(n), left(n, -1), right(n, -1);
        value[0] = levels[0];
        int count = 1;
        queue<int> queue;
        queue.push(0);
        int pos = 1;
        while (!queue.empty() && pos < n) {
            int parent = queue.front();
            queue.pop();
            int leftEntry = levels[pos];
            int rightEntry = pos + 1 < n ? levels[pos + 1] : -1;
            if (leftEntry != -1) {
                left[parent] = count;
                queue.push(count);
                value[count] = leftEntry;
                count++;
            }
            if (rightEntry != -1) {
                right[parent] = count;
                queue.push(count);
                value[count] = rightEntry;
                count++;
            }
            pos += 2;
        }
        vector<int> out;
        stack<int> stack;
        int node = 0;
        while (!stack.empty() || node != -1) {
            while (node != -1) {
                stack.push(node);
                node = left[node];
            }
            node = stack.top();
            stack.pop();
            int current = value[node];
            out.push_back(current);
            node = right[node];
        }
        return out;
    }
};
