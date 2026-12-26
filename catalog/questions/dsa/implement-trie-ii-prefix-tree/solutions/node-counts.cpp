class Trie {
    struct Node {
        int pass = 0;  // stored copies that start with the text up to this node
        int end = 0;   // stored copies that end exactly here
        Node* next[26] = {};
    };
    Node* root;

    Node* find(const string& text) const {
        Node* node = root;
        for (char ch : text) {
            node = node->next[ch - 'a'];
            if (node == nullptr) return nullptr;
        }
        return node;
    }

public:
    Trie() : root(new Node()) {}

    void insert(string word) {
        Node* node = root;
        for (char ch : word) {
            Node*& child = node->next[ch - 'a'];
            if (child == nullptr) child = new Node();
            node = child;
            node->pass++;
        }
        node->end++;
    }

    int countWordsEqualTo(string word) {
        Node* node = find(word);
        int ends = node == nullptr ? 0 : node->end;
        return ends;
    }

    int countWordsStartingWith(string prefix) {
        Node* node = find(prefix);
        int passes = node == nullptr ? 0 : node->pass;
        return passes;
    }

    void erase(string word) {
        Node* node = root;
        for (char ch : word) {
            node = node->next[ch - 'a'];
            node->pass--;
        }
        node->end--;
    }
};
