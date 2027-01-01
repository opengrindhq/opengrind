#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> reportWords(string& text, int start, int end) {
        vector<string> words;
        string letters;
        for (int i = start; i <= end; i++) {
            char c = i < end ? text[i] : ' ';
            if (c != ' ') {
                letters += c;
            } else if (!letters.empty()) {
                words.push_back(letters);
                letters.clear();
            }
        }
        vector<string> repeated;
        for (size_t i = 0; i < words.size(); i++) {
            const string& word = words[i];
            int count = 0;
            for (const string& other : words)
                if (other == word) count++;
            if (count > 1 && find(repeated.begin(), repeated.end(), word) == repeated.end())
                repeated.push_back(word);
        }
        sort(repeated.begin(), repeated.end());
        vector<string> out;
        out.push_back(to_string(words.size()));
        for (const string& word : repeated) out.push_back(word);
        return out;
    }
};
