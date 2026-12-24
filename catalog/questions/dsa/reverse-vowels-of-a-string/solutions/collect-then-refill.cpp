#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string reverseVowels(string s) {
        string backwards;
        for (char c : s) {
            if (isVowel(c)) {
                backwards.push_back(c);
            }
        }
        reverse(backwards.begin(), backwards.end());
        string out;
        int k = 0;
        for (int i = 0; i < (int)s.size(); i++) {
            char c = s[i];
            if (isVowel(c)) {
                out.push_back(backwards[k]);
                k++;
            } else {
                out.push_back(c);
            }
        }
        return out;
    }

private:
    bool isVowel(char c) {
        return string("aeiouAEIOU").find(c) != string::npos;
    }
};
