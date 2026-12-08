#include <vector>
using namespace std;

class Solution {
public:
    vector<int> leafNodes(vector<int>& preorder) {
        vector<int> leaves;
        int n = preorder.size();
        for (int i = 0; i + 2 < n; i++) {
            if (preorder[i] != -1 && preorder[i + 1] == -1 && preorder[i + 2] == -1) {
                leaves.push_back(preorder[i]);
            }
        }
        return leaves;
    }
};
