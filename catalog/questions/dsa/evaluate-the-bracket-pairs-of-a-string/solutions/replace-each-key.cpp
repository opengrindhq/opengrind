#include <string>
#include <vector>
using namespace std;

class Solution {
    // Copy s, writing value wherever pair starts.
    string replaceAll(const string& s, const string& pair, const string& value) {
        string next;
        size_t i = 0;
        while (i < s.size()) {
            if (s.compare(i, pair.size(), pair) == 0) {
                next += value;
                i += pair.size();
            } else {
                next += s[i++];
            }
        }
        return next;
    }

public:
    string evaluate(string s, vector<vector<string>>& knowledge) {
        for (auto& entry : knowledge) {
            string pair = "(" + entry[0] + ")";
            s = replaceAll(s, pair, entry[1]);
        }
        string out;
        size_t i = 0;
        while (i < s.size()) {
            if (s[i] == '(') {
                out += "?";
                i = s.find(')', i) + 1;
            } else {
                out += s[i++];
            }
        }
        return out;
    }
};
