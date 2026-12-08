#include <string>
using namespace std;

class WordDictionary {
    struct Node {
        Node* next[26] = {};
        bool end = false;
    };
    Node* root = new Node();

    bool matchFrom(Node* node, const string& word, size_t i) {
        if (i == word.size()) return node->end;
        if (word[i] == '.') {
            for (Node* child : node->next) {
                if (child && matchFrom(child, word, i + 1)) return true;
            }
            return false;
        }
        Node* child = node->next[word[i] - 'a'];
        return child && matchFrom(child, word, i + 1);
    }

public:
    WordDictionary() {}

    void addWord(string word) {
        Node* node = root;
        for (char c : word) {
            Node*& child = node->next[c - 'a'];
            if (!child) child = new Node();
            node = child;
        }
        node->end = true;
    }

    bool search(string word) {
        return matchFrom(root, word, 0);
    }
};
