#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> spellChecker(vector<string>& dictionary, string query) {
        if (find(dictionary.begin(), dictionary.end(), query) != dictionary.end()) return {};
        for (int length = (int)query.size(); length > 0; length--) {
            string prefix = query.substr(0, length);
            vector<string> found;
            for (const string& word : dictionary) {
                bool matches = word.compare(0, prefix.size(), prefix) == 0;
                if (matches) found.push_back(word);
            }
            if (!found.empty()) return found;
        }
        return {};
    }
};
