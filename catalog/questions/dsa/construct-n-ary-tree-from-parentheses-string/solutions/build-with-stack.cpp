#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    Node* buildTree(string s) {
        vector<Node*> stack;
        Node* root = nullptr;
        int count = 0;
        for (char ch : s) {
            if (ch == '(') {
                Node* node = new Node(++count, vector<Node*>());
                if (stack.empty()) root = node;
                else stack.back()->children.push_back(node);
                stack.push_back(node);
            } else {
                stack.pop_back();
            }
        }
        return root;
    }
};
