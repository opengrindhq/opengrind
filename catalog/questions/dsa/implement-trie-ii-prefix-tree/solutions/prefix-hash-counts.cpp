class Trie {
    unordered_map<string, int> equal;     // whole word -> stored copies of it
    unordered_map<string, int> prefixes;  // prefix -> stored copies that start with it

    void change(const string& word, int step) {
        equal[word] += step;
        for (size_t end = 1; end <= word.size(); end++) {
            prefixes[word.substr(0, end)] += step;
        }
    }

public:
    Trie() {}

    void insert(string word) {
        change(word, 1);
    }

    int countWordsEqualTo(string word) {
        auto it = equal.find(word);
        return it == equal.end() ? 0 : it->second;
    }

    int countWordsStartingWith(string prefix) {
        auto it = prefixes.find(prefix);
        return it == prefixes.end() ? 0 : it->second;
    }

    void erase(string word) {
        change(word, -1);
    }
};
