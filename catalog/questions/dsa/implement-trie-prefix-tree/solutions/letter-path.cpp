class Trie {
    struct TrieNode {
        TrieNode* next[26] = {};
        bool end = false;  // a stored word ends here
    };
    TrieNode* root;

    TrieNode* walk(const string& text) const {
        TrieNode* node = root;
        for (char ch : text) {
            node = node->next[ch - 'a'];
            if (node == nullptr) return nullptr;
        }
        return node;
    }

public:
    Trie() : root(new TrieNode()) {}

    void insert(string word) {
        TrieNode* node = root;
        for (char ch : word) {
            TrieNode*& child = node->next[ch - 'a'];
            if (child == nullptr) child = new TrieNode();
            node = child;
        }
        node->end = true;
    }

    bool search(string word) {
        TrieNode* node = walk(word);
        return node != nullptr && node->end;
    }

    bool startsWith(string prefix) {
        return walk(prefix) != nullptr;
    }
};
