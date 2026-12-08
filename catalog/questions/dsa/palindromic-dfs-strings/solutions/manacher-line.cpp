#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> findAnswer(vector<int>& parent, string s) {
        int n = parent.size();
        vector<vector<int>> children(n);
        for (int v = 1; v < n; v++) children[parent[v]].push_back(v);

        // Pre-order with the last child first, reversed: each node comes after its children, in increasing child order.
        vector<int> preorder;
        vector<int> stack = {0};
        while (!stack.empty()) {
            int v = stack.back();
            stack.pop_back();
            preorder.push_back(v);
            for (int c : children[v]) stack.push_back(c);
        }
        vector<int> order(preorder.rbegin(), preorder.rend());

        vector<int> position(n);
        for (int i = 0; i < n; i++) position[order[i]] = i;
        vector<int> size(n, 1);
        for (int v : order) {
            if (v != 0) size[parent[v]] += size[v];
        }

        // Letters with a separator between each, so odd and even palindromes both have a centre.
        int m = 2 * n + 1;
        vector<char> text(m, '#');
        for (int i = 0; i < n; i++) text[2 * i + 1] = s[order[i]];
        vector<int> radius(m, 0);
        int center = 0, right = 0;
        for (int i = 0; i < m; i++) {
            if (i < right) radius[i] = min(right - i, radius[2 * center - i]);
            while (i - radius[i] - 1 >= 0 && i + radius[i] + 1 < m && text[i - radius[i] - 1] == text[i + radius[i] + 1]) {
                radius[i]++;
            }
            if (i + radius[i] > right) {
                center = i;
                right = i + radius[i];
            }
        }

        vector<bool> answer(n);
        for (int v = 0; v < n; v++) {
            int r = position[v];
            int left = r - size[v] + 1;
            answer[v] = radius[left + r + 1] >= r - left;
        }
        return answer;
    }
};
