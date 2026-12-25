#include <algorithm>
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
        vector<string> ordered = words;
        sort(ordered.begin(), ordered.end(),
             [](const string& a, const string& b) { return a.back() < b.back(); });
        vector<string> answer;
        for (size_t i = 0; i < ordered.size(); i++) {
            const string& word = ordered[i];
            string letters = word.substr(0, word.size() - 1);
            answer.push_back(letters);
        }
        string sentence;
        for (size_t i = 0; i < answer.size(); i++) {
            if (i > 0) sentence += ' ';
            sentence += answer[i];
        }
        return sentence;
    }
};
