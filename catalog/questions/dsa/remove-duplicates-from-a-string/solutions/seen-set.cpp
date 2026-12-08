#include <string>
using namespace std;

class Solution {
public:
    string removeDuplicates(string s) {
        bool seen[26] = {false};
        string out;
        for (char ch : s) {
            int i = ch - 'a';
            if (!seen[i]) {
                seen[i] = true;
                out += ch;
            }
        }
        return out;
    }
};
