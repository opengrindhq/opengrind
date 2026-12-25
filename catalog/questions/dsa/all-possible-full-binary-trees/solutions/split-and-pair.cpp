#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<TreeNode*> allPossibleFBT(int n) {
        map<int, vector<TreeNode*>> memo;
        return build(n, memo);
    }

private:
    vector<TreeNode*> build(int m, map<int, vector<TreeNode*>>& memo) {
        if (m % 2 == 0) return {};
        if (m == 1) return {new TreeNode(0, nullptr, nullptr)};
        auto found = memo.find(m);
        if (found != memo.end()) return found->second;
        vector<TreeNode*> trees;
        for (int left = 1; left <= m - 2; left += 2) {
            int right = m - 1 - left;
            vector<TreeNode*> leftTrees = build(left, memo);
            vector<TreeNode*> rightTrees = build(right, memo);
            for (TreeNode* leftTree : leftTrees) {
                for (TreeNode* rightTree : rightTrees) {
                    TreeNode* tree = new TreeNode(0, leftTree, rightTree);
                    trees.push_back(tree);
                }
            }
        }
        memo[m] = trees;
        return trees;
    }
};
