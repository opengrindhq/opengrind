#include <string>
using namespace std;

class Solution {
public:
    bool canConstruct(string ransomNote, string magazine) {
        string available = magazine; // the letters nobody has used yet
        for (char letter : ransomNote) {
            size_t place = available.find(letter);
            if (place == string::npos) {
                return false; // no copy of this letter is left
            }
            available.erase(place, 1); // used: it can't serve another letter
        }
        return true;
    }
};
