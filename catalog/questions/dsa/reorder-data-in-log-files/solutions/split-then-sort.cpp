#include <string>
#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    vector<string> reorderLogFiles(vector<string>& logs) {
        vector<string> words, numbers;
        for (const string& log : logs) {
            size_t space = log.find(' ');
            char first = log[space + 1];
            (first >= '0' && first <= '9' ? numbers : words).push_back(log);
        }
        sort(words.begin(), words.end(), [](const string& a, const string& b) {
            size_t sa = a.find(' '), sb = b.find(' ');
            string textA = a.substr(sa + 1), textB = b.substr(sb + 1);
            if (textA != textB) return textA < textB;
            return a.substr(0, sa) < b.substr(0, sb);
        });
        words.insert(words.end(), numbers.begin(), numbers.end());
        return words;
    }
};
