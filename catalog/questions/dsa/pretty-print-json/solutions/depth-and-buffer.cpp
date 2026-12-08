#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> prettyPrint(string text) {
        vector<string> lines;
        int depth = 0;
        string pending;
        for (char ch : text) {
            if (ch == '{' || ch == '[') {
                lines.push_back(indent(depth) + pending + ch);
                depth++;
                pending.clear();
            } else if (ch == '}' || ch == ']') {
                if (!pending.empty()) lines.push_back(indent(depth) + pending);
                depth--;
                pending = string(1, ch);
            } else if (ch == ',') {
                lines.push_back(indent(depth) + pending + ',');
                pending.clear();
            } else {
                pending += ch;
            }
        }
        if (!pending.empty()) lines.push_back(indent(depth) + pending);
        return lines;
    }

private:
    string indent(int depth) {
        return string(4 * depth, ' ');
    }
};
