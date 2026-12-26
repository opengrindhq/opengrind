#include <string>
using namespace std;

class Solution {
public:
    string removeDuplicates(string s) {
        bool seen[26] = {false};
        string out;
        for (char ch : s) {
            int letter = ch - 'a';
            if (!seen[letter]) {
                seen[letter] = true;
                out += ch;
            }
        }
        return out;
    }
};
