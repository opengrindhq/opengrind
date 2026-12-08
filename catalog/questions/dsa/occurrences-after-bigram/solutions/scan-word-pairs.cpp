#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> findOccurrences(string text, string first, string second) {
        vector<string> words;
        string current;
        for (char c : text) {
            if (c == ' ') {
                words.push_back(current);
                current.clear();
            } else {
                current += c;
            }
        }
        words.push_back(current);

        vector<string> result;
        for (size_t i = 0; i + 2 < words.size(); i++) {
            if (words[i] == first && words[i + 1] == second) {
                result.push_back(words[i + 2]);
            }
        }
        return result;
    }
};
