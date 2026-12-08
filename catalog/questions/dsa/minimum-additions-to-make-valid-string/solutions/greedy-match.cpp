#include <string>
using namespace std;

class Solution {
public:
    int addMinimum(string word) {
        int expected = 0;  // the position in abc that the next letter of the word has to land on
        int added = 0;
        for (char ch : word) {
            int letter = ch - 'a';
            // The letters from the expected position forward to this one, going around the cycle, must be inserted.
            added += ((letter - expected) % 3 + 3) % 3;
            expected = (letter + 1) % 3;
        }
        // Finish the last block of abc.
        added += (3 - expected) % 3;
        return added;
    }
};
