#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    string evaluate(string s, vector<vector<string>>& knowledge) {
        unordered_map<string, string> values;
        for (auto& entry : knowledge) values[entry[0]] = entry[1];
        string parts;
        size_t i = 0;
        while (i < s.size()) {
            char ch = s[i];
            if (ch == '(') {
                size_t close = s.find(')', i);
                string key = s.substr(i + 1, close - i - 1);
                auto it = values.find(key);
                if (it == values.end()) parts += "?";
                else parts += it->second;
                i = close + 1;
            } else {
                parts += ch;
                i += 1;
            }
        }
        return parts;
    }
};
