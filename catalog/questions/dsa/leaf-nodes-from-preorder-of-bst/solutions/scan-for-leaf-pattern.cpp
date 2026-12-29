#include <vector>
using namespace std;

class Solution {
public:
    vector<int> leafNodes(vector<int>& preorder) {
        vector<int> leaves;
        int n = preorder.size();
        for (int i = 0; i + 2 < n; i++) {
            int value = preorder[i], first = preorder[i + 1], second = preorder[i + 2];
            // A node with -1 in both entries after it has no children.
            if (value != -1 && first == -1 && second == -1) {
                leaves.push_back(value);
            }
        }
        return leaves;
    }
};
