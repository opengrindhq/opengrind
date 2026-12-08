#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    string decodeString(string s) {
        vector<pair<string, int>> saved;
        string text;
        int count = 0;
        for (char ch : s) {
            if (ch >= '0' && ch <= '9') {
                count = count * 10 + (ch - '0');
            } else if (ch == '[') {
                saved.push_back({text, count});
                text.clear();
                count = 0;
            } else if (ch == ']') {
                string outer = saved.back().first;
                int times = saved.back().second;
                saved.pop_back();
                string inner = text;
                text = outer;
                for (int i = 0; i < times; i++) text += inner;
            } else {
                text += ch;
            }
        }
        return text;
    }
};
