#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> findAnswer(vector<int>& parent, string s) {
        int n = parent.size();
        vector<vector<int>> children(n);
        for (int child = 1; child < n; child++) children[parent[child]].push_back(child);

        vector<bool> answer;
        for (int start = 0; start < n; start++) {
            string text;
            // A stack of (node, finished): a node's letter is added after its children, the children in increasing order.
            vector<pair<int, bool>> stack = {{start, false}};
            while (!stack.empty()) {
                auto [node, finished] = stack.back();
                stack.pop_back();
                if (finished) {
                    text += s[node];
                } else {
                    stack.push_back({node, true});
                    for (int k = (int)children[node].size() - 1; k >= 0; k--) stack.push_back({children[node][k], false});
                }
            }
            string backwards(text.rbegin(), text.rend());
            answer.push_back(text == backwards);
        }
        return answer;
    }
};
