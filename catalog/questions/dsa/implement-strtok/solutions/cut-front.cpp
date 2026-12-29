#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> tokenize(string& text, string& delimiters) {
        vector<string> tokens;
        string rest = text;
        while (!rest.empty()) {
            size_t end = 0;
            while (end < rest.size() && delimiters.find(rest[end]) == string::npos) {
                end++;
            }
            if (end > 0) {
                string token = rest.substr(0, end);
                tokens.push_back(token);
            }
            rest = end < rest.size() ? rest.substr(end + 1) : "";
        }
        return tokens;
    }
};
