#include <string>
using namespace std;

class WordDictionary {
    struct Node {
        Node* next[26] = {};  // the node after each letter
        bool end = false;     // a stored word ends here
    };
    Node* root = new Node();

    // node is where the first i letters of the query lead.
    bool match(Node* node, const string& word, size_t i) {
        if (i == word.size()) return node->end;  // the query is used up: does a stored word end here?
        char letter = word[i];
        if (letter == '.') {
            for (int key = 0; key < 26; key++) {  // a dot tries every letter that comes next
                Node* child = node->next[key];
                if (child && match(child, word, i + 1)) return true;
            }
            return false;
        }
        Node* child = node->next[letter - 'a'];
        return child && match(child, word, i + 1);
    }

public:
    WordDictionary() {}

    void addWord(string word) {
        Node* node = root;
        for (char letter : word) {
            Node*& child = node->next[letter - 'a'];
            if (!child) child = new Node();
            node = child;
        }
        node->end = true;
    }

    bool search(string word) {
        return match(root, word, 0);
    }
};
