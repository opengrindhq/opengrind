#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> tokenize(string& text, string& delimiters) {
        vector<string> tokens;
        size_t i = 0, n = text.size();
        while (i < n) {
            if (delimiters.find(text[i]) != string::npos) {
                i++;
                continue;
            }
            size_t j = i;
            while (j < n && delimiters.find(text[j]) == string::npos) {
                j++;
            }
            string token = text.substr(i, j - i);
            tokens.push_back(token);
            i = j;
        }
        return tokens;
    }
};
