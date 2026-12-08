#include <sstream>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string sortSentence(string s) {
        vector<string> words;
        istringstream in(s);
        string word;
        while (in >> word) {
            words.push_back(word);
        }
        vector<string> slots(words.size());
        for (const string& w : words) {
            slots[w.back() - '1'] = w.substr(0, w.size() - 1);
        }
        string out;
        for (size_t i = 0; i < slots.size(); i++) {
            if (i > 0) out += ' ';
            out += slots[i];
        }
        return out;
    }
};
