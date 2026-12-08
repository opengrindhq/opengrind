#include <string>
using namespace std;

class Solution {
public:
    string extractDigits(string s) {
        string out;
        for (char c : s) {
            if (c >= '0' && c <= '9') out += c;
        }
        return out;
    }
};
