class Trie {
    vector<string> words;

public:
    Trie() {}

    void insert(string word) {
        words.push_back(word);
    }

    bool search(string word) {
        for (size_t i = 0; i < words.size(); i++) {
            const string& w = words[i];
            if (w == word) return true;
        }
        return false;
    }

    bool startsWith(string prefix) {
        for (size_t i = 0; i < words.size(); i++) {
            const string& w = words[i];
            if (w.compare(0, prefix.size(), prefix) == 0) return true;
        }
        return false;
    }
};
