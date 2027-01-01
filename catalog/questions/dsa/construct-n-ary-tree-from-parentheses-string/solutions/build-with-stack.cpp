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
                count++;
                Node* node = new Node(count, vector<Node*>());
                if (stack.empty()) {
                    root = node;
                } else {
                    Node* parent = stack.back();
                    parent->children.push_back(node);
                }
                stack.push_back(node);
            } else {
                stack.pop_back();  // The pair that just closed: its node gets no more children.
            }
        }
        return root;
    }
};
