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

    // The colon that belongs to the first question mark of text.
    int matchingColon(const string& text) {
        int unmatched = 0;  // Question marks read so far whose colon has not come yet.
        for (int k = 1; k < (int)text.size(); k++) {
            if (text[k] == '?') {
                unmatched++;
            } else if (text[k] == ':') {
                unmatched--;
                if (unmatched == 0) return k;
            }
        }
        return -1;
    }

    // Builds the subtree that text describes.
    Node* build(const string& text) {
        Node* node = makeNode(text[0]);
        if (text.size() > 1) {
            int colon = matchingColon(text);
            node->left = build(text.substr(2, colon - 2));
            node->right = build(text.substr(colon + 1));
        }
        return node;
    }

public:
    vector<string> ternaryTree(string expression) {
        vector<string> out;
        vector<Node*> queue = {build(expression)};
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
