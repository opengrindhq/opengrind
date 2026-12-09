#include <string>
using namespace std;

class Solution {
public:
    string tenthLine(string text) {
        size_t start = 0;
        for (int i = 0; i < 9; i++) {
            size_t newline = text.find('\n', start);
            if (newline == string::npos) return "";
            start = newline + 1;
        }
        size_t end = text.find('\n', start);
        if (end == string::npos) return text.substr(start);
        return text.substr(start, end - start);
    }
};
