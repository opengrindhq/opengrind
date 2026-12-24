#include <functional>
#include <string>
#include <unordered_map>
using namespace std;

class Solution {
public:
    vector<TreeNode*> findDuplicateSubtrees(TreeNode* root) {
        // Each distinct subtree gets a number; 0 stands for a missing child.
        unordered_map<string, int> numbers;
        unordered_map<int, int> seen;
        vector<TreeNode*> answer;
        function<int(TreeNode*)> label = [&](TreeNode* node) -> int {
            if (node == nullptr) return 0;
            int left = label(node->left);
            int right = label(node->right);
            string key = to_string(node->val) + "," + to_string(left) + "," + to_string(right);
            if (numbers.find(key) == numbers.end()) {
                int next = (int)numbers.size() + 1;
                numbers[key] = next;
            }
            int number = numbers[key];
            int copies = ++seen[number];
            if (copies == 2) answer.push_back(node);
            return number;
        };
        label(root);
        return answer;
    }
};
