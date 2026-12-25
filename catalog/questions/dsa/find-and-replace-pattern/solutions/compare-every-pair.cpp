#include <string>
#include <vector>
using namespace std;

class Solution {
    bool matches(const string& word, const string& pattern) {
        int n = pattern.size();
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                bool sameInPattern = pattern[i] == pattern[j];
                bool sameInWord = word[i] == word[j];
                if (sameInPattern != sameInWord) return false;
            }
        }
        return true;
    }

public:
    vector<string> findAndReplacePattern(vector<string>& words, string pattern) {
        vector<string> out;
        for (const string& word : words) {
            if (matches(word, pattern)) out.push_back(word);
        }
        return out;
    }
};
