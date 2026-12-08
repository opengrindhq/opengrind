#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string deleteLine(string text, int index) {
        vector<string> lines;
        string current;
        for (char c : text) {
            if (c == '\n') {
                lines.push_back(current);
                current.clear();
            } else {
                current += c;
            }
        }
        lines.push_back(current);

        string result;
        bool first = true;
        for (int i = 0; i < (int)lines.size(); i++) {
            if (i == index) continue;
            if (!first) result += '\n';
            result += lines[i];
            first = false;
        }
        return result;
    }
};
