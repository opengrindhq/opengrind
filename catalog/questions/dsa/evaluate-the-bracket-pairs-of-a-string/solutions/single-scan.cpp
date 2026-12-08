#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    string evaluate(string s, vector<vector<string>>& knowledge) {
        unordered_map<string, string> values;
        for (auto& pair : knowledge) values[pair[0]] = pair[1];
        string out;
        size_t i = 0;
        while (i < s.size()) {
            if (s[i] == '(') {
                size_t close = s.find(')', i);
                auto it = values.find(s.substr(i + 1, close - i - 1));
                if (it == values.end()) out += "?";
                else out += it->second;
                i = close + 1;
            } else {
                out += s[i++];
            }
        }
        return out;
    }
};
