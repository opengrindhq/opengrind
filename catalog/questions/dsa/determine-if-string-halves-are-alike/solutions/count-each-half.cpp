#include <string>
using namespace std;

class Solution {
public:
    bool halvesAreAlike(string s) {
        const string vowels = "aeiouAEIOU";
        int half = (int)s.size() / 2, first = 0, second = 0;
        for (int i = 0; i < (int)s.size(); i++) {
            bool isVowel = vowels.find(s[i]) != string::npos;
            if (isVowel) {
                if (i < half) first++;
                else second++;
            }
        }
        return first == second;
    }
};
