#include <string>
using namespace std;

class Solution {
public:
    int rearrangeCharacters(string s, string target) {
        string letters = s;
        int made = 0;
        while (made < (int)s.size()) { // a copy uses at least one letter, so there are never more copies than that
            string spare = letters; // the letters no copy has used yet
            for (char letter : target) {
                size_t place = spare.find(letter);
                if (place == string::npos) {
                    return made;
                }
                spare.erase(place, 1); // used: nothing else can take it
            }
            letters = spare;
            made++;
        }
        return made;
    }
};
