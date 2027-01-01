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

        vector<string> kept;
        for (int number = 0; number < (int)lines.size(); number++) {
            if (number != index) kept.push_back(lines[number]);
        }

        string result;
        for (size_t i = 0; i < kept.size(); i++) {
            if (i > 0) result += '\n';
            result += kept[i];
        }
        return result;
    }
};
