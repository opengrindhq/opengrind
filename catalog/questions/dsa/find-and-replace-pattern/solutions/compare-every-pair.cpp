#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> findAndReplacePattern(vector<string>& words, string pattern) {
        vector<string> out;
        int n = pattern.size();
        for (const string& word : words) {
            bool ok = true;
            for (int i = 0; i < n && ok; i++) {
                for (int j = i + 1; j < n && ok; j++) {
                    bool sameInPattern = pattern[i] == pattern[j];
                    bool sameInWord = word[i] == word[j];
                    if (sameInPattern != sameInWord) ok = false;
                }
            }
            if (ok) out.push_back(word);
        }
        return out;
    }
};
