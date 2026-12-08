#include <string>
using namespace std;

class Solution {
public:
    string replaceSpaces(string text) {
        string out;
        for (char ch : text) {
            if (ch == ' ') {
                out += "@40";
            } else {
                out += ch;
            }
        }
        return out;
    }
};
