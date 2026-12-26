#include <string>
using namespace std;

class Solution {
public:
    string removeAllOccurrences(string s, char x) {
        string kept;
        for (char ch : s) {
            if (ch != x) kept += ch;
        }
        return kept;
    }
};
