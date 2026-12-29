#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> findAnswer(vector<int>& parent, string s) {
        int n = parent.size();
        vector<vector<int>> children(n);
        for (int child = 1; child < n; child++) children[parent[child]].push_back(child);

        // Each node before its children, the last child first. Read backwards, that is every node after
        // its children, in increasing child order.
        vector<int> preorder;
        vector<int> stack = {0};
        while (!stack.empty()) {
            int top = stack.back();
            stack.pop_back();
            preorder.push_back(top);
            for (int child : children[top]) stack.push_back(child);
        }
        vector<int> order(preorder.rbegin(), preorder.rend());
        string line;
        for (int v : order) line += s[v];

        // Every node's string is the block of `line` that ends at the node.
        vector<int> size(n, 1), first(n, 0), last(n, 0);
        for (int end = 0; end < n; end++) {
            int node = order[end];
            int start = end - size[node] + 1;
            first[node] = start;
            last[node] = end;
            if (node != 0) size[parent[node]] += size[node];
        }

        // A separator on each side of every letter, so odd and even blocks both have a middle.
        string text = "#";
        for (char letter : line) {
            text += letter;
            text += '#';
        }
        int m = text.size();

        // radius[i]: how many steps out from i the two sides still match.
        vector<int> radius(m, 0);
        // The palindrome found so far that ends furthest right.
        int left = 0, right = 0;
        for (int i = 0; i < m; i++) {
            int known = 0;
            if (i < right) {
                int mirror = left + right - i;
                known = min(right - i, radius[mirror]);
            }
            int low = i - known - 1, high = i + known + 1;
            while (low >= 0 && high < m && text[low] == text[high]) {
                low--;
                high++;
            }
            radius[i] = high - i - 1;
            if (high - 1 > right) {
                left = low + 1;
                right = high - 1;
            }
        }

        vector<bool> answer(n);
        for (int x = 0; x < n; x++) {
            int middle = first[x] + last[x] + 1;
            // Steps from the middle of the block to its last letter.
            int need = last[x] - first[x];
            answer[x] = radius[middle] >= need;
        }
        return answer;
    }
};
