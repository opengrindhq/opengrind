#include <sstream>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string sortSentence(string s) {
        vector<string> words;
        istringstream in(s);
        string token;
        while (in >> token) {
            words.push_back(token);
        }
        vector<string> slots(words.size());
        for (size_t i = 0; i < words.size(); i++) {
            const string& word = words[i];
            int digit = word.back() - '0';
            int position = digit - 1;  // digits count from 1, slots from 0
            string letters = word.substr(0, word.size() - 1);
            slots[position] = letters;
        }
        string sentence;
        for (size_t i = 0; i < slots.size(); i++) {
            if (i > 0) sentence += ' ';
            sentence += slots[i];
        }
        return sentence;
    }
};
