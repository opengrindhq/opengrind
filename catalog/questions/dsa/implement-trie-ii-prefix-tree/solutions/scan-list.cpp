class Trie {
    vector<string> words;

public:
    Trie() {}

    void insert(string word) {
        words.push_back(word);
    }

    int countWordsEqualTo(string word) {
        int matches = 0;
        for (const string& stored : words) {
            if (stored == word) matches++;
        }
        return matches;
    }

    int countWordsStartingWith(string prefix) {
        int matches = 0;
        for (const string& stored : words) {
            if (stored.compare(0, prefix.size(), prefix) == 0) matches++;
        }
        return matches;
    }

    void erase(string word) {
        words.erase(find(words.begin(), words.end(), word));  // takes out one copy only
    }
};
