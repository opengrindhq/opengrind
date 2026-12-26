#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    struct Node {
        char op;
        char letter;
        Node* left;
        Node* right;
    };

    string prefixToInfix(string& expression) {
        // Read right to left: each operator takes the top two pieces. The first one popped is its left operand.
        vector<Node*> stack;
        for (int i = (int)expression.size() - 1; i >= 0; i--) {
            char ch = expression[i];
            Node* node = new Node{0, 0, nullptr, nullptr};
            if (ch == '+' || ch == '-' || ch == '*' || ch == '/') {
                node->op = ch;
                node->left = stack.back();
                stack.pop_back();
                node->right = stack.back();
                stack.pop_back();
            } else {
                node->letter = ch;
            }
            stack.push_back(node);
        }
        // Write the last piece out in order. The to-write list replaces recursion, so long chains never hit the call-stack limit.
        string out;
        vector<pair<Node*, char>> work;
        work.push_back(pair<Node*, char>(stack.back(), 0));
        while (!work.empty()) {
            pair<Node*, char> item = work.back();
            work.pop_back();
            if (item.first == nullptr) {
                out += item.second;
            } else if (item.first->letter != 0) {
                out += item.first->letter;
            } else {
                work.push_back(pair<Node*, char>(nullptr, ')'));
                work.push_back(pair<Node*, char>(item.first->right, 0));
                work.push_back(pair<Node*, char>(nullptr, item.first->op));
                work.push_back(pair<Node*, char>(item.first->left, 0));
                work.push_back(pair<Node*, char>(nullptr, '('));
            }
        }
        return out;
    }
};
