#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string deleteLine(string text, int index) {
        int total = count(text.begin(), text.end(), '\n') + 1;
        vector<string> kept;
        for (int number = 0; number < total; number++) {
            if (number == index) continue;
            // The text can't say where a line starts, so walk there from the top.
            size_t start = 0;
            for (int passed = 0; passed < number; passed++) {
                start = text.find('\n', start) + 1;
            }
            size_t end = text.find('\n', start);
            if (end == string::npos) end = text.size();
            string line = text.substr(start, end - start);
            kept.push_back(line);
        }

        string result;
        for (size_t i = 0; i < kept.size(); i++) {
            if (i > 0) result += '\n';
            result += kept[i];
        }
        return result;
    }
};
