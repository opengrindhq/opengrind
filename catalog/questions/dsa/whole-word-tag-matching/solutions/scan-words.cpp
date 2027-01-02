#include <cctype>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> wholeWordTags(string sentence, vector<string>& tags) {
        vector<string> words;
        string word;
        for (char c : sentence) {
            if (c == ' ') {
                if (!word.empty()) words.push_back(word);
                word.clear();
            } else {
                word += (char)tolower((unsigned char)c);
            }
        }
        if (!word.empty()) words.push_back(word);
        vector<string> result;
        for (const string& tag : tags) {
            string lowered;
            for (char c : tag) lowered += (char)tolower((unsigned char)c);
            for (int i = 0; i < (int)words.size(); i++) {
                if (words[i] == lowered) {
                    result.push_back(tag);
                    break;
                }
            }
        }
        return result;
    }
};
