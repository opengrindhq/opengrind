#include <sstream>
#include <string>
using namespace std;

class Solution {
public:
    string toGoatLatin(string sentence) {
        string result;
        stringstream words(sentence);
        string word;
        int place = 0;
        while (words >> word) {
            place++;
            char first = word[0];
            bool vowel = string("aeiouAEIOU").find(first) != string::npos;
            string changed = vowel ? word : word.substr(1) + first;
            changed += "ma";
            changed += string(place, 'a');
            if (!result.empty()) {
                result += ' ';
            }
            result += changed;
        }
        return result;
    }
};
