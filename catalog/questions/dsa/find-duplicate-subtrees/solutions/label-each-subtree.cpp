#include <functional>
#include <map>
#include <tuple>
using namespace std;

class Solution {
public:
    vector<TreeNode*> findDuplicateSubtrees(TreeNode* root) {
        // Each distinct subtree gets a number; 0 stands for a missing child.
        map<tuple<int, int, int>, int> numbers;
        map<int, int> seen;
        vector<TreeNode*> answer;
        function<int(TreeNode*)> label = [&](TreeNode* node) -> int {
            if (node == nullptr) return 0;
            int left = label(node->left);
            int right = label(node->right);
            auto key = make_tuple(node->val, left, right);
            if (numbers.find(key) == numbers.end()) numbers[key] = (int)numbers.size() + 1;
            int number = numbers[key];
            if (++seen[number] == 2) answer.push_back(node);
            return number;
        };
        label(root);
        return answer;
    }
};
