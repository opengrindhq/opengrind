#include <array>
#include <sstream>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string replaceWords(vector<string>& dictionary, string sentence) {
        // trie[node] holds the 26 children of a node, -1 where there is none. rootEnd marks where a root ends.
        array<int, 26> blank;
        blank.fill(-1);
        vector<array<int, 26>> trie(1, blank);
        vector<bool> rootEnd(1, false);
        for (const string& root : dictionary) {
            int node = 0;
            for (char ch : root) {
                bool isNew = trie[node][ch - 'a'] == -1;
                if (isNew) {
                    trie[node][ch - 'a'] = (int)trie.size();
                    trie.push_back(blank);
                    rootEnd.push_back(false);
                }
                node = trie[node][ch - 'a'];
            }
            rootEnd[node] = true;
        }

        string out;
        stringstream words(sentence);
        string word;
        while (getline(words, word, ' ')) {
            string replacement = word;
            int node = 0;
            for (size_t i = 0; i < word.size(); i++) {
                int child = trie[node][word[i] - 'a'];
                if (child == -1) break;
                node = child;
                if (rootEnd[node]) {
                    replacement = word.substr(0, i + 1);
                    break;
                }
            }
            if (!out.empty()) out += ' ';
            out += replacement;
        }
        return out;
    }
};
