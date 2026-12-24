#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string longestWord(vector<string>& words) {
        string best;
        for (const string& word : words) {
            vector<string> prefixes;
            for (size_t k = 1; k < word.size(); k++) prefixes.push_back(word.substr(0, k));
            bool built = true;
            for (const string& prefix : prefixes) {
                if (find(words.begin(), words.end(), prefix) == words.end()) {
                    built = false;
                    break;
                }
            }
            if (built && (word.size() > best.size() || (word.size() == best.size() && word < best))) best = word;
        }
        return best;
    }
};
