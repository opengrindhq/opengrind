#include <string>
using namespace std;

class Solution {
public:
    bool checkStrings(string s1, string s2) {
        int balance[2][26] = {};
        for (size_t i = 0; i < s1.size(); i++) {
            balance[i % 2][s1[i] - 'a']++;
            balance[i % 2][s2[i] - 'a']--;
        }
        for (int group = 0; group < 2; group++)
            for (int letter = 0; letter < 26; letter++)
                if (balance[group][letter] != 0) return false;
        return true;
    }
};
