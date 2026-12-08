#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string uncommonCharacters(string s1, string s2) {
        vector<bool> in1(26, false), in2(26, false);
        for (char c : s1) in1[c - 'a'] = true;
        for (char c : s2) in2[c - 'a'] = true;
        string result;
        for (int i = 0; i < 26; i++) {
            if (in1[i] != in2[i]) result += char('a' + i);
        }
        return result;
    }
};
