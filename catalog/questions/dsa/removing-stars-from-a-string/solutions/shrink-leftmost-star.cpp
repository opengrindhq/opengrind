#include <string>
using namespace std;

class Solution {
public:
    string removeStars(string s) {
        string chars = s;
        while (chars.find('*') != string::npos) {
            size_t i = chars.find('*');
            // No star is left of i, so the letter just before it is still standing and is the one it cancels.
            size_t letter = i - 1;
            chars.erase(letter, 2);
        }
        return chars;
    }
};
