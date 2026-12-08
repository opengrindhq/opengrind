#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> findAndReplacePattern(vector<string>& words, string pattern) {
        vector<string> out;
        for (const string& word : words) {
            char forward[26] = {0};
            char backward[26] = {0};
            bool ok = true;
            for (size_t i = 0; i < pattern.size() && ok; i++) {
                int p = pattern[i] - 'a';
                int c = word[i] - 'a';
                if (forward[p] == 0) forward[p] = word[i];
                if (backward[c] == 0) backward[c] = pattern[i];
                if (forward[p] != word[i] || backward[c] != pattern[i]) ok = false;
            }
            if (ok) out.push_back(word);
        }
        return out;
    }
};
