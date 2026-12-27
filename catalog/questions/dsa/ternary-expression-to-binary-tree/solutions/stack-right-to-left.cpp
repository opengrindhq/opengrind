#include <deque>
#include <string>
#include <vector>
using namespace std;

class Solution {
    struct Node {
        char letter;
        Node* left;
        Node* right;
    };
    deque<Node> nodes;  // Owns every node; a deque never moves the ones it holds.

    Node* makeNode(char letter) {
        nodes.push_back(Node{letter, nullptr, nullptr});
        return &nodes.back();
    }

public:
    vector<string> ternaryTree(string expression) {
        vector<Node*> pending;  // Finished subtrees that still wait for their condition, the newest last.
        int n = expression.size();
        for (int i = n - 1; i >= 0; i--) {
            char c = expression[i];
            if (c == '?' || c == ':') continue;
            Node* node = makeNode(c);
            if (i + 1 < n && expression[i + 1] == '?') {
                node->left = pending.back();  // The true branch was finished last.
                pending.pop_back();
                node->right = pending.back();
                pending.pop_back();
            }
            pending.push_back(node);
        }

        vector<string> out;
        vector<Node*> queue = {pending.back()};
        size_t head = 0;
        while (head < queue.size()) {
            Node* node = queue[head];
            head++;
            if (node == nullptr) {
                out.push_back("#");
                continue;
            }
            out.push_back(string(1, node->letter));
            queue.push_back(node->left);
            queue.push_back(node->right);
        }
        while (!out.empty() && out.back() == "#") out.pop_back();
        return out;
    }
};
