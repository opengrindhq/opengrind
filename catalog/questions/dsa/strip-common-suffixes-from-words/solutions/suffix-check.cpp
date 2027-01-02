#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string stripSuffixes(string text) {
        const vector<string> endings = {"ing", "ed", "ly"};
        vector<string> words = {""};
        for (char c : text) {
            if (c == ' ') words.push_back("");
            else words.back() += c;
        }
        vector<string> out;
        for (const string& word : words) {
            string kept = word;
            for (const string& ending : endings) {
                int before = (int)word.size() - (int)ending.size();  // letters in front of the ending
                if (before > 0 && word.compare(before, ending.size(), ending) == 0) {
                    kept = word.substr(0, before);
                    break;
                }
            }
            out.push_back(kept);
        }
        string joined = out[0];
        for (size_t i = 1; i < out.size(); i++) joined += ' ' + out[i];
        return joined;
    }
};
