#include <string>
using namespace std;

class Solution {
public:
    string removeVowels(string text) {
        const string vowels = "aeiouAEIOU";
        string out;
        for (char ch : text) {
            if (vowels.find(ch) == string::npos) {
                out += ch;
            }
        }
        return out;
    }
};
