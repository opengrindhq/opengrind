#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    Node* cloneTree(Node* root) {
        if (root == nullptr) return nullptr;
        Node* copyRoot = new Node(root->val, {});
        vector<pair<Node*, Node*>> stack{{root, copyRoot}};
        while (!stack.empty()) {
            pair<Node*, Node*> top = stack.back();
            stack.pop_back();
            Node* original = top.first;
            Node* copy = top.second;
            for (Node* child : original->children) {
                Node* childCopy = new Node(child->val, {});
                copy->children.push_back(childCopy);
                stack.push_back({child, childCopy});
            }
        }
        return copyRoot;
    }
};
