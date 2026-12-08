#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string stripSuffixes(string text) {
        const vector<string> endings = {"ing", "ed", "ly"};
        string out;
        size_t start = 0;
        while (true) {
            size_t end = text.find(' ', start);
            if (end == string::npos) end = text.size();
            string word = text.substr(start, end - start);
            for (const string& ending : endings) {
                if (word.size() > ending.size() && word.compare(word.size() - ending.size(), ending.size(), ending) == 0) {
                    word.erase(word.size() - ending.size());
                    break;
                }
            }
            out += word;
            if (end == text.size()) break;
            out += ' ';
            start = end + 1;
        }
        return out;
    }
};
