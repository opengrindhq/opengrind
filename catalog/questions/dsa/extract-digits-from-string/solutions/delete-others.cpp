#include <string>
using namespace std;

class Solution {
public:
    string extractDigits(string s) {
        string text = s;
        int i = 0;
        while (i < (int)text.size()) {
            char ch = text[i];
            if (ch >= '0' && ch <= '9') i++;
            else text.erase(i, 1);
        }
        return text;
    }
};
