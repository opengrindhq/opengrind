#include <string>
using namespace std;

class Solution {
public:
    int maxNumberOfBalloons(string text) {
        string letters = text;
        int made = 0;
        while (true) {
            string spare = letters; // the letters no copy has used yet
            for (char letter : string("balloon")) {
                size_t place = spare.find(letter);
                if (place == string::npos) {
                    return made;
                }
                spare.erase(place, 1); // used: nothing else can take it
            }
            letters = spare;
            made++;
        }
    }
};
