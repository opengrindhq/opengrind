#include <cctype>
#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> wholeWordTags(string sentence, vector<string>& tags) {
        set<string> words;
        string word;
        for (char c : sentence) {
            if (c == ' ') {
                if (!word.empty()) words.insert(word);
                word.clear();
            } else {
                word += (char)tolower((unsigned char)c);
            }
        }
        if (!word.empty()) words.insert(word);
        vector<string> out;
        for (const string& tag : tags) {
            string lower;
            for (char c : tag) lower += (char)tolower((unsigned char)c);
            if (words.count(lower)) out.push_back(tag);
        }
        return out;
    }
};
