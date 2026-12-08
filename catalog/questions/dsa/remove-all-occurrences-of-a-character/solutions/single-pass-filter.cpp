#include <string>
using namespace std;

class Solution {
public:
    string removeAllOccurrences(string s, char x) {
        string out;
        for (char c : s) {
            if (c != x) out += c;
        }
        return out;
    }
};
