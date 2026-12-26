#include <string>
#include <vector>
#include <cctype>
using namespace std;

class Solution {
public:
    string reverseOnlyLetters(string s) {
        vector<char> letters;
        for (char c : s) {
            if (isalpha((unsigned char)c)) letters.push_back(c);
        }
        string out;
        for (char c : s) {
            if (isalpha((unsigned char)c)) {
                char taken = letters.back();  // the last letter not used yet
                letters.pop_back();
                out.push_back(taken);
            } else {
                out.push_back(c);
            }
        }
        return out;
    }
};
