#include <cctype>
#include <string>
using namespace std;

class Solution {
public:
    string toPascalCase(string text) {
        string out;
        bool startOfWord = true;
        for (char ch : text) {
            if (ch == ' ') {
                startOfWord = true;
            } else {
                out += startOfWord ? static_cast<char>(toupper(ch)) : ch;
                startOfWord = false;
            }
        }
        return out;
    }
};
