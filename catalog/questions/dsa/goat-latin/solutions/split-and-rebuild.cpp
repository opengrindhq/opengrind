#include <sstream>
#include <string>
using namespace std;

class Solution {
public:
    string toGoatLatin(string sentence) {
        const string vowels = "aeiouAEIOU";
        stringstream words(sentence);
        string out, word;
        int place = 0;
        while (words >> word) {
            place++;
            char first = word[0];
            string base = vowels.find(first) != string::npos ? word : word.substr(1) + first;
            string ending = "ma" + string(place, 'a');
            string changed = base + ending;
            if (place > 1) {
                out += ' ';
            }
            out += changed;
        }
        return out;
    }
};
