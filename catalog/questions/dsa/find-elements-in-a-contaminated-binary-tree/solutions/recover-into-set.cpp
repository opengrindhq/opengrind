#include <unordered_set>
using namespace std;

class FindElements {
    // Every value the tree can hold, recovered once when the object is built.
    unordered_set<int> values;

    void recover(TreeNode* node, int value) {
        if (node == nullptr) return;
        values.insert(value);
        recover(node->left, 2 * value + 1);
        recover(node->right, 2 * value + 2);
    }

public:
    FindElements(TreeNode* root) {
        recover(root, 0);
    }

    bool find(int target) {
        return values.count(target) > 0;
    }
};
