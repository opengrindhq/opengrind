#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> braceExpansion(string s) {
        vector<string> words = {""};
        size_t i = 0;
        while (i < s.size()) {
            if (s[i] == '{') {
                size_t end = s.find('}', i);
                // Every word so far is extended by each option of the group.
                vector<string> options;
                string current;
                for (size_t k = i + 1; k < end; k++) {
                    if (s[k] == ',') {
                        options.push_back(current);
                        current.clear();
                    } else {
                        current += s[k];
                    }
                }
                options.push_back(current);
                vector<string> next;
                for (const string& word : words) {
                    for (const string& option : options) {
                        next.push_back(word + option);
                    }
                }
                words = next;
                i = end + 1;
            } else {
                for (string& word : words) word += s[i];
                i++;
            }
        }
        sort(words.begin(), words.end());
        return words;
    }
};
